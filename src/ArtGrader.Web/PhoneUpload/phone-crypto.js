// ChaCha20-Poly1305 (RFC 8439) for the phone page. The page comes over plain HTTP, where the browser does not offer
// crypto.subtle, so it brings its own. The server decrypts with .NET's ChaCha20Poly1305. Checked against the test
// vectors of RFC 8439 (PhoneUploadCryptoTests).
const phoneCrypto = (() => {
    const rotl = (v, n) => (v << n) | (v >>> (32 - n));

    const quarter = (s, a, b, c, d) => {
        s[a] = (s[a] + s[b]) | 0; s[d] = rotl(s[d] ^ s[a], 16);
        s[c] = (s[c] + s[d]) | 0; s[b] = rotl(s[b] ^ s[c], 12);
        s[a] = (s[a] + s[b]) | 0; s[d] = rotl(s[d] ^ s[a], 8);
        s[c] = (s[c] + s[d]) | 0; s[b] = rotl(s[b] ^ s[c], 7);
    };

    const words = (bytes) => {
        const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
        return Array.from({ length: bytes.length / 4 }, (_, i) => view.getUint32(i * 4, true));
    };

    const block = (keyWords, counter, nonceWords, out) => {
        const input = new Uint32Array([0x61707865, 0x3320646e, 0x79622d32, 0x6b206574, ...keyWords, counter, ...nonceWords]);
        const s = new Uint32Array(input);
        for (let i = 0; i < 10; i++) {
            quarter(s, 0, 4, 8, 12); quarter(s, 1, 5, 9, 13); quarter(s, 2, 6, 10, 14); quarter(s, 3, 7, 11, 15);
            quarter(s, 0, 5, 10, 15); quarter(s, 1, 6, 11, 12); quarter(s, 2, 7, 8, 13); quarter(s, 3, 4, 9, 14);
        }
        const view = new DataView(out.buffer);
        for (let i = 0; i < 16; i++) {
            view.setUint32(i * 4, (s[i] + input[i]) >>> 0, true);
        }
    };

    const chacha20 = (key, counter, nonce, data) => {
        const keyWords = words(key);
        const nonceWords = words(nonce);
        const stream = new Uint8Array(64);
        const result = new Uint8Array(data.length);
        for (let offset = 0; offset < data.length; offset += 64, counter++) {
            block(keyWords, counter, nonceWords, stream);
            const end = Math.min(64, data.length - offset);
            for (let i = 0; i < end; i++) {
                result[offset + i] = data[offset + i] ^ stream[i];
            }
        }
        return result;
    };

    // Poly1305 with 26-bit limbs, as in the public-domain poly1305-donna.
    const poly1305 = (key, message) => {
        const k = (i) => key[i] | (key[i + 1] << 8);
        const t = Array.from({ length: 8 }, (_, i) => k(i * 2));
        const r = [
            t[0] & 0x1fff,
            ((t[0] >>> 13) | (t[1] << 3)) & 0x1fff,
            ((t[1] >>> 10) | (t[2] << 6)) & 0x1f03,
            ((t[2] >>> 7) | (t[3] << 9)) & 0x1fff,
            ((t[3] >>> 4) | (t[4] << 12)) & 0x00ff,
            (t[4] >>> 1) & 0x1ffe,
            ((t[4] >>> 14) | (t[5] << 2)) & 0x1fff,
            ((t[5] >>> 11) | (t[6] << 5)) & 0x1f81,
            ((t[6] >>> 8) | (t[7] << 8)) & 0x1fff,
            (t[7] >>> 5) & 0x007f,
        ];
        const pad = Array.from({ length: 8 }, (_, i) => k(16 + i * 2));
        const h = new Array(10).fill(0);
        const d = new Array(10);

        const blocks = (m, offset, final) => {
            const hibit = final ? 0 : 1 << 11;
            const b = (i) => m[offset + i] | (m[offset + i + 1] << 8);
            const t0 = b(0), t1 = b(2), t2 = b(4), t3 = b(6), t4 = b(8), t5 = b(10), t6 = b(12), t7 = b(14);
            h[0] += t0 & 0x1fff;
            h[1] += ((t0 >>> 13) | (t1 << 3)) & 0x1fff;
            h[2] += ((t1 >>> 10) | (t2 << 6)) & 0x1fff;
            h[3] += ((t2 >>> 7) | (t3 << 9)) & 0x1fff;
            h[4] += ((t3 >>> 4) | (t4 << 12)) & 0x1fff;
            h[5] += (t4 >>> 1) & 0x1fff;
            h[6] += ((t4 >>> 14) | (t5 << 2)) & 0x1fff;
            h[7] += ((t5 >>> 11) | (t6 << 5)) & 0x1fff;
            h[8] += ((t6 >>> 8) | (t7 << 8)) & 0x1fff;
            h[9] += (t7 >>> 5) | hibit;

            let c = 0;
            for (let i = 0; i < 10; i++) {
                let sum = c;
                for (let j = 0; j < 10; j++) {
                    sum += h[j] * (j <= i ? r[i - j] : 5 * r[i + 10 - j]);
                    if (j === 4) {
                        c = sum >>> 13;
                        sum &= 0x1fff;
                    }
                }
                c += sum >>> 13;
                d[i] = sum & 0x1fff;
            }
            c = ((c << 2) + c) | 0;
            c = (c + d[0]) | 0;
            d[0] = c & 0x1fff;
            c >>>= 13;
            d[1] += c;
            for (let i = 0; i < 10; i++) {
                h[i] = d[i];
            }
        };

        const full = message.length - (message.length % 16);
        for (let offset = 0; offset < full; offset += 16) {
            blocks(message, offset, false);
        }
        if (full < message.length) {
            const last = new Uint8Array(16);
            last.set(message.subarray(full));
            last[message.length - full] = 1;
            blocks(last, 0, true);
        }

        let c = h[1] >>> 13;
        h[1] &= 0x1fff;
        for (let i = 2; i < 10; i++) {
            h[i] += c;
            c = h[i] >>> 13;
            h[i] &= 0x1fff;
        }
        h[0] += c * 5;
        c = h[0] >>> 13;
        h[0] &= 0x1fff;
        h[1] += c;
        c = h[1] >>> 13;
        h[1] &= 0x1fff;
        h[2] += c;

        const g = new Array(10);
        g[0] = h[0] + 5;
        c = g[0] >>> 13;
        g[0] &= 0x1fff;
        for (let i = 1; i < 10; i++) {
            g[i] = h[i] + c;
            c = g[i] >>> 13;
            g[i] &= 0x1fff;
        }
        g[9] -= 1 << 13;
        let mask = (c ^ 1) - 1;
        for (let i = 0; i < 10; i++) {
            g[i] &= mask;
        }
        mask = ~mask;
        for (let i = 0; i < 10; i++) {
            h[i] = (h[i] & mask) | g[i];
        }

        h[0] = (h[0] | (h[1] << 13)) & 0xffff;
        h[1] = ((h[1] >>> 3) | (h[2] << 10)) & 0xffff;
        h[2] = ((h[2] >>> 6) | (h[3] << 7)) & 0xffff;
        h[3] = ((h[3] >>> 9) | (h[4] << 4)) & 0xffff;
        h[4] = ((h[4] >>> 12) | (h[5] << 1) | (h[6] << 14)) & 0xffff;
        h[5] = ((h[6] >>> 2) | (h[7] << 11)) & 0xffff;
        h[6] = ((h[7] >>> 5) | (h[8] << 8)) & 0xffff;
        h[7] = ((h[8] >>> 8) | (h[9] << 5)) & 0xffff;

        const tag = new Uint8Array(16);
        let f = h[0] + pad[0];
        h[0] = f & 0xffff;
        for (let i = 1; i < 8; i++) {
            f = (((h[i] + pad[i]) | 0) + (f >>> 16)) | 0;
            h[i] = f & 0xffff;
        }
        for (let i = 0; i < 8; i++) {
            tag[i * 2] = h[i] & 0xff;
            tag[i * 2 + 1] = h[i] >>> 8;
        }
        return tag;
    };

    const padded = (length) => (16 - (length % 16)) % 16;

    // Returns ciphertext followed by the 16-byte tag, as .NET's ChaCha20Poly1305 expects them.
    const seal = (key, nonce, plaintext, aad) => {
        const polyKey = chacha20(key, 0, nonce, new Uint8Array(32));
        const ciphertext = chacha20(key, 1, nonce, plaintext);
        const macLength = aad.length + padded(aad.length) + ciphertext.length + padded(ciphertext.length) + 16;
        const mac = new Uint8Array(macLength);
        mac.set(aad, 0);
        const cipherAt = aad.length + padded(aad.length);
        mac.set(ciphertext, cipherAt);
        const lengths = new DataView(mac.buffer, macLength - 16);
        lengths.setUint32(0, aad.length, true);
        lengths.setUint32(8, ciphertext.length, true);
        const result = new Uint8Array(ciphertext.length + 16);
        result.set(ciphertext, 0);
        result.set(poly1305(polyKey, mac), ciphertext.length);
        return result;
    };

    return { seal, chacha20, poly1305 };
})();

if (typeof module !== 'undefined') {
    module.exports = phoneCrypto;
}
