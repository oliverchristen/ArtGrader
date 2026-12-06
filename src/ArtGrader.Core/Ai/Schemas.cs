using System.Text.Json.Nodes;
using ArtGrader.Core.Domain;

namespace ArtGrader.Core.Ai;

internal static class Schemas
{
    public static JsonObject Rubric() =>
        Obj(
            new JsonObject
            {
                ["categories"] = Arr(
                    Obj(
                        new JsonObject
                        {
                            ["name"] = Str(),
                            ["criteria"] = Arr(
                                Obj(
                                    new JsonObject
                                    {
                                        ["text"] = Str(),
                                        ["assessedBy"] = Enum("ai", "teacher"),
                                        ["competence"] = Enum([
                                            .. Curricula.Current.Competences.Select(c => c.Code),
                                        ]),
                                    }
                                )
                            ),
                        }
                    )
                ),
            }
        );

    public static JsonObject Grading() =>
        Obj(
            new JsonObject
            {
                ["description"] = Str(
                    "A short, factual description of what the photos show (2 to 4 sentences)."
                ),
                ["criteria"] = Arr(
                    Obj(
                        new JsonObject
                        {
                            ["criterionId"] = Str(),
                            ["level"] = Enum("exceeded", "met", "partly", "not"),
                            ["between"] = Bool(
                                "true: the work is between \"level\" and the next higher level."
                            ),
                            ["justification"] = Str(),
                            ["confidence"] = Enum("high", "medium", "low"),
                        }
                    )
                ),
                ["overallComment"] = Str("Overall feedback to the pupil, 2 to 4 sentences."),
                ["strengths"] = Arr(Str()),
                ["nextSteps"] = Arr(Str()),
            }
        );

    private static JsonObject Obj(JsonObject properties)
    {
        var required = new JsonArray();
        foreach (var property in properties)
        {
            required.Add(property.Key);
        }
        return new JsonObject
        {
            ["type"] = "object",
            ["properties"] = properties,
            ["required"] = required,
            ["additionalProperties"] = false,
        };
    }

    private static JsonObject Arr(JsonObject items) =>
        new() { ["type"] = "array", ["items"] = items };

    private static JsonObject Str(string? description = null)
    {
        var node = new JsonObject { ["type"] = "string" };
        if (description is not null)
        {
            node["description"] = description;
        }
        return node;
    }

    private static JsonObject Bool(string description) =>
        new() { ["type"] = "boolean", ["description"] = description };

    private static JsonObject Enum(params string[] values)
    {
        var array = new JsonArray();
        foreach (var value in values)
        {
            array.Add(value);
        }
        return new JsonObject { ["type"] = "string", ["enum"] = array };
    }
}
