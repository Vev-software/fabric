using System.Text.Json;
using Vev.Fabric.Contracts.Taxonomy;

namespace Vev.Fabric.Contracts.Tests;

public sealed class TaxonomyCatalogTests
{
    [Fact]
    public void History_identifiers_agree_across_both_sdks_and_the_conformance_sample()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var sdk = File.ReadAllText(Path.Combine(root, "sdk", "typescript", "src", "index.ts"));
        using var sample = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "conformance", "samples", "taxonomy-catalog.sample.json")));
        var expected = new (string Id, string Alias, TaxonomyKind Kind, bool Reserved)[]
        {
            (AtlasTaxonomy.HistoryView.Value, "historyView", TaxonomyKind.Feature, false),
            (AtlasTaxonomy.HistoryTimeline.Value, "historyTimeline", TaxonomyKind.Feature, true),
            (AtlasTaxonomy.HistoryWindowMonths.Value, "historyWindowMonths", TaxonomyKind.Limit, false)
        };
        Assert.Equal(3, Capabilities.All.Count(c => c.Id.StartsWith("atlas.history.", StringComparison.Ordinal)));
        foreach (var (id, alias, kind, reserved) in expected)
        {
            var definition = Assert.Single(Capabilities.All, c => c.Id == id);
            Assert.Equal(kind, definition.Kind);
            Assert.Equal(reserved, definition.Reserved);
            Assert.Contains($"{alias}: \"{id}\"", sdk);
            var row = Assert.Single(sample.RootElement.GetProperty("capabilities").EnumerateArray(), c => c.GetProperty("id").GetString() == id);
            Assert.Equal(kind.ToString(), row.GetProperty("kind").GetString());
            Assert.Equal(reserved, row.GetProperty("reserved").GetBoolean());
            Assert.Equal(definition.Description, row.GetProperty("description").GetString());
        }
        Assert.Equal("atlas.history.view", AtlasTaxonomy.HistoryView.Value);
        Assert.Equal("atlas.history.timeline", AtlasTaxonomy.HistoryTimeline.Value);
        Assert.Equal("atlas.history.window-months", AtlasTaxonomy.HistoryWindowMonths.Value);
        Assert.False(TaxonomyCatalog.IsWellFormedLimitKey("atlas.history.windowMonths"));
    }

    [Fact]
    public void Relations_identifier_and_description_match_the_SDK_and_conformance_sample()
    {
        var definition = Assert.Single(Capabilities.All, c => c.Id == AtlasTaxonomy.LandscapeShareRelations.Value);
        Assert.Equal("atlas.landscape.share.relations", definition.Id);
        Assert.True(definition.Reserved);
        Assert.Equal(TaxonomyKind.Feature, definition.Kind);
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var sdk = File.ReadAllText(Path.Combine(root, "sdk", "typescript", "src", "index.ts"));
        Assert.Contains($"landscapeShareRelations: \"{definition.Id}\"", sdk);
        using var sample = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "conformance", "samples", "taxonomy-catalog.sample.json")));
        var relation = Assert.Single(sample.RootElement.GetProperty("capabilities").EnumerateArray(),
            c => c.GetProperty("id").GetString() == definition.Id);
        Assert.Equal(definition.Description, relation.GetProperty("description").GetString());
        Assert.True(relation.GetProperty("reserved").GetBoolean());
    }

    [Fact]
    public void CapabilityIds_Are_Unique_And_WellFormed()
    {
        var ids = Capabilities.All.Select(capability => capability.Id).ToArray();

        Assert.Equal(ids.Length, ids.Distinct(StringComparer.Ordinal).Count());
        Assert.All(ids, id => Assert.True(TaxonomyCatalog.IsWellFormedCapabilityId(id), id));
    }

    [Fact]
    public void Weekli_Identifiers_Agree_Across_Sdk_Catalogue_And_Conformance_Sample_Without_Default_Grants()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var typescript = File.ReadAllText(Path.Combine(root, "sdk", "typescript", "src", "index.ts"));
        using var sample = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "conformance", "samples", "taxonomy-catalog.sample.json")));
        var expected = new (string Id, TaxonomyKind Kind)[]
        {
            (WeekliTaxonomy.PlanningExtended.Value, TaxonomyKind.Feature), (WeekliTaxonomy.AiText.Value, TaxonomyKind.Feature), (WeekliTaxonomy.AiImage.Value, TaxonomyKind.Feature),
            (WeekliTaxonomy.PlanningHorizonDays.Value, TaxonomyKind.Limit), (WeekliTaxonomy.AiTextAttemptsMonth.Value, TaxonomyKind.Limit), (WeekliTaxonomy.AiImageAttemptsMonth.Value, TaxonomyKind.Limit), (WeekliTaxonomy.PlansExtra.Value, TaxonomyKind.Limit),
            (WeekliTaxonomy.AiTextAttemptsDay.Value, TaxonomyKind.Limit), (WeekliTaxonomy.AiTextAttemptsWeek.Value, TaxonomyKind.Limit), (WeekliTaxonomy.AiImageAttemptsWeek.Value, TaxonomyKind.Limit)
        };
        Assert.Equal(10, Capabilities.All.Count(c => c.Id.StartsWith("weekli.", StringComparison.Ordinal)));
        foreach (var (id, kind) in expected)
        {
            var definition = Assert.Single(Capabilities.All, c => c.Id == id);
            Assert.Equal(kind, definition.Kind); Assert.False(definition.Reserved);
            Assert.Contains($"\"{id}\"", typescript);
            var row = Assert.Single(sample.RootElement.GetProperty("capabilities").EnumerateArray(), c => c.GetProperty("id").GetString() == id);
            Assert.Equal(kind.ToString(), row.GetProperty("kind").GetString());
            Assert.False(row.GetProperty("reserved").GetBoolean());
        }
    }

    [Theory]
    [InlineData("weekli.ai.text.attempts.day", "aiTextAttemptsDay")]
    [InlineData("weekli.ai.text.attempts.week", "aiTextAttemptsWeek")]
    [InlineData("weekli.ai.image.attempts.week", "aiImageAttemptsWeek")]
    public void Weekli_short_window_limits_match_the_SDK_alias_and_sample_description(string id, string alias)
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var typescript = File.ReadAllText(Path.Combine(root, "sdk", "typescript", "src", "index.ts"));
        using var sample = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "conformance", "samples", "taxonomy-catalog.sample.json")));
        var definition = Assert.Single(Capabilities.All, c => c.Id == id);
        var row = Assert.Single(sample.RootElement.GetProperty("capabilities").EnumerateArray(), c => c.GetProperty("id").GetString() == id);

        Assert.Contains($"{alias}: \"{id}\"", typescript);
        Assert.StartsWith(row.GetProperty("description").GetString()!.TrimEnd('.'), definition.Description, StringComparison.Ordinal);
    }

    [Fact]
    public void Sprig_ids_are_registered_with_their_kind_and_mirrored_in_the_SDK_and_sample()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var typescript = File.ReadAllText(Path.Combine(root, "sdk", "typescript", "src", "index.ts"));
        var sample = File.ReadAllText(Path.Combine(root, "conformance", "samples", "taxonomy-catalog.sample.json"));
        var expected = new (string Id, TaxonomyKind Kind)[]
        {
            (SprigTaxonomy.AiBuild.Value, TaxonomyKind.Feature), (SprigTaxonomy.AiTokensMonth.Value, TaxonomyKind.Limit)
        };

        Assert.Equal(expected.Length, Capabilities.All.Count(c => c.Id.StartsWith("sprig.", StringComparison.Ordinal)));
        foreach (var (id, kind) in expected)
        {
            Assert.Equal(kind, Assert.Single(Capabilities.All, c => c.Id == id).Kind);
            Assert.Contains($"\"{id}\"", typescript);
            Assert.Contains($"\"{id}\"", sample);
        }
    }

    [Fact]
    public void LimitKeys_Are_WellFormed()
    {
        var limitIds = Capabilities.All
            .Where(capability => capability.Kind == TaxonomyKind.Limit)
            .Select(capability => capability.Id);

        Assert.All(limitIds, id => Assert.True(TaxonomyCatalog.IsWellFormedLimitKey(id), id));
    }

    [Fact]
    public void Reserved_Capabilities_Are_The_Canonical_Atlas_Commercial_Seams()
    {
        // Fabric is the single source of truth for the reserved (paid) capability ids. Downstream
        // editions of the Atlas product key their
        // gates on exactly these strings, so pin the set here and let it fail closed on drift.
        var reserved = Capabilities.All
            .Where(capability => capability is { Kind: TaxonomyKind.Feature, Reserved: true })
            .Select(capability => capability.Id)
            .OrderBy(id => id, StringComparer.Ordinal)
            .ToArray();

        string[] expected =
        [
            "atlas.ai.generate",
            "atlas.ai.review",
            "atlas.ai.structure.bulk",
            "atlas.analysis.apm",
            "atlas.analysis.eol",
            "atlas.analysis.integration-map",
            "atlas.analysis.roadmap",
            "atlas.data.introspection",
            "atlas.data.overlap",
            "atlas.data.quality",
            "atlas.discovery.ingestion",
            "atlas.export.archimate",
            "atlas.history.timeline",
            "atlas.landscape.share",
            "atlas.landscape.share.relations",
        ];

        Assert.Equal(expected.OrderBy(id => id, StringComparer.Ordinal), reserved);
    }

    [Fact]
    public void ArchiMate_Export_Is_A_Reserved_Commercial_Seam()
    {
        // atlas.export.archimate is granted by Starter-or-higher bundles (issue #44), so it is a paid
        // seam, not a free portability escape hatch — the portable bundle stays the free exit.
        var archimate = Assert.Single(
            Capabilities.All, capability => capability.Id == AtlasTaxonomy.ExportArchiMate.Value);

        Assert.True(archimate.Reserved, "atlas.export.archimate must be reserved (paid) in the canonical taxonomy.");
    }

    [Fact]
    public void Bulk_Structuring_Is_Reserved_While_Free_Structuring_Remains_Unreserved()
    {
        var bulk = Assert.Single(Capabilities.All, capability => capability.Id == AtlasTaxonomy.AiStructureBulk.Value);
        var free = Assert.Single(Capabilities.All, capability => capability.Id == AtlasTaxonomy.AiStructure.Value);
        Assert.True(bulk.Reserved);
        Assert.Equal(TaxonomyKind.Feature, bulk.Kind);
        Assert.False(free.Reserved);
    }

    [Fact]
    public void ReasonCodes_Are_Unique()
    {
        var codes = Reasons.All.Select(reason => reason.Code).ToArray();

        Assert.Equal(codes.Length, codes.Distinct(StringComparer.Ordinal).Count());
    }

    [Theory]
    [InlineData("atlas:asset/app-checkout", true)]
    [InlineData("portic:provider/openai-primary", true)]
    [InlineData("Atlas:Asset", false)]
    [InlineData("atlas asset", false)]
    public void ResourceIds_Follow_Naming_Rules(string value, bool expected)
    {
        Assert.Equal(expected, TaxonomyCatalog.IsWellFormedResourceId(value));
    }

    [Fact]
    public void CatalogDocument_Deserializes_From_Sample()
    {
        var samplesDirectory = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "conformance", "samples"));

        var json = File.ReadAllText(Path.Combine(samplesDirectory, "taxonomy-catalog.sample.json"));
        var document = JsonSerializer.Deserialize<TaxonomyCatalogDocument>(json, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        Assert.NotNull(document);
        Assert.NotEmpty(document!.Capabilities);
        Assert.NotEmpty(document.Reasons);
    }
}
