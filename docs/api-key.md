# An API key for Claude

ArtGrader uses Claude, the AI of Anthropic, to make suggestions for the assessment. For this, ArtGrader needs an
**API key**: a long password that starts with `sk-ant-`. With it, Anthropic knows who pays for the use. This guide
shows how to get a key in about 10 minutes.

**First try ArtGrader without a key.** On the start page, click **Try the demo assignment**. ArtGrader then opens an
assignment with five example drawings and finished AI suggestions. You can examine the suggestions, change levels,
complete works and export the PDF, all without a key.

![The start page with the button «Try the demo assignment»](screenshots/en/demo-start.webp)

## What it costs

Anthropic bills by use. A Claude subscription (Pro, Max) does not include this use; the API is a separate account.

| | With Claude Opus 5.5, thoroughness «High» |
|---|---|
| One work | about 8 centimes |
| A class with 25 works | about CHF 2 |
| 25 pupils, 6 assignments in one school year | about CHF 12 |

Anthropic shows the prices in US dollars. The values above are approximate, because the cost depends on the size of
the photos and the length of the assessment grid. **Claude Sonnet 5.5** (Settings → Model) costs less.

You pay in advance: you buy credit, and ArtGrader uses it. When the credit is empty, ArtGrader stops and shows an
error. There is no invoice after the use, if you do not switch on the automatic reload.

## Step by step

1. **Make an account.** Open [platform.claude.com](https://platform.claude.com) and register with your e-mail address.
   Confirm the e-mail from Anthropic. If the school pays, ask first if the school already has an account.
2. **Buy credit.** In the settings of the account, open **Billing**, enter a credit card and buy a small amount, for
   example USD 10. This is enough for several classes. Leave the automatic reload off.
3. **Set a limit (optional).** Under **Limits**, you can set a maximum amount for each month. Then the costs cannot
   become higher than this amount.
4. **Make the key.** Open **API Keys** and click **Create Key**. Enter the name «ArtGrader». Copy the key
   immediately: Anthropic shows it only one time.
5. **Enter the key in ArtGrader.** In ArtGrader, open **Settings**, select **Claude** and paste the key in the field
   **API key**. ArtGrader saves it automatically.

![The settings in ArtGrader: Claude selected, below the field for the API key](screenshots/en/api-key.webp)

## Safety

- Keep the key secret, like a password. Each person who has it can use your credit.
- ArtGrader stores the key encrypted on this computer. A copy of the data folder does not show it.
- If somebody else knows the key, or the computer is lost: delete the key on platform.claude.com under **API Keys**
  and make a new one.
- Anthropic says that it does not use data from the API for training. Names of pupils never go to Anthropic. The
  overview for the school management (ArtGrader → Settings → Data protection) gives the details.

## Without Claude

If you do not want a key, a local model can assess the works on your own computer, with no costs and without
internet. It is slower and less accurate and needs a computer with 32 GB of memory or more. See «Local model instead
of the cloud» in the [README](../README.md).
