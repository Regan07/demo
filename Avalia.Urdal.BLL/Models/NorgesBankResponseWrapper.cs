using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class NorgesBankJson
    {
        public NorgesBankMeta Meta { get; set; }
        public NorgesBankData Data { get; set; }
    }

    public class NorgesBankData
    {
        public NorgesBankDataSet[] DataSets { get; set; }
        public NorgesBankStructure Structure { get; set; }
    }

    public class NorgesBankDataSet
    {
        public NorgesBankDataSetLink[] Links { get; set; }
        public DateTimeOffset ReportingBegin { get; set; }
        public DateTimeOffset ReportingEnd { get; set; }
        public string Action { get; set; }
        public Dictionary<string, NorgesBankSeriesValue> Series { get; set; }
    }

    public class NorgesBankDataSetLink
    {
        public string Rel { get; set; }
        public string Urn { get; set; }
    }

    public class NorgesBankSeriesValue
    {
        public long[] Attributes { get; set; }
        public Dictionary<string, string[]> Observations { get; set; }
    }

    public class NorgesBankObservations
    {
        public string[] The0 { get; set; }
    }

    public class NorgesBankStructure
    {
        public NorgesBankDataSetLink[] Links { get; set; }
        public string Name { get; set; }
        public NorgesBankDescriptions Names { get; set; }
        public string Description { get; set; }
        public NorgesBankDescriptions Descriptions { get; set; }
        public NorgesBankDimensions Dimensions { get; set; }
        public NorgesBankAttributes Attributes { get; set; }
    }

    public class NorgesBankAttributes
    {
        public object[] Dataset { get; set; }
        public NorgesBankAttributesSeries[] Series { get; set; }
        public object[] Observation { get; set; }
    }

    public class NorgesBankAttributesSeries
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public NorgesBankRelationship Relationship { get; set; }
        public object Role { get; set; }
        public NorgesBankPurpleValue[] Values { get; set; }
    }

    public class NorgesBankRelationship
    {
        public string[] Dimensions { get; set; }
    }

    public class NorgesBankPurpleValue
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class NorgesBankDescriptions
    {
        public string En { get; set; }
    }

    public class NorgesBankDimensions
    {
        public object[] Dataset { get; set; }
        public NorgesBankDimensionsSeries[] Series { get; set; }
        public NorgesBankObservation[] Observation { get; set; }
    }

    public class NorgesBankObservation
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long KeyPosition { get; set; }
        public string Role { get; set; }
        public NorgesBankObservationValue[] Values { get; set; }
    }

    public class NorgesBankObservationValue
    {
        public DateTimeOffset Start { get; set; }
        public DateTimeOffset End { get; set; }
        public DateTimeOffset Id { get; set; }
        public DateTimeOffset Name { get; set; }
    }

    public class NorgesBankDimensionsSeries
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long KeyPosition { get; set; }
        public object Role { get; set; }
        public NorgesBankFluffyValue[] Values { get; set; }
    }

    public class NorgesBankFluffyValue
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class NorgesBankMeta
    {
        public string Id { get; set; }
        public DateTimeOffset Prepared { get; set; }
        public bool Test { get; set; }
        public Guid DatasetId { get; set; }
        public NorgesBankReceiver Sender { get; set; }
        public NorgesBankReceiver Receiver { get; set; }
        public NorgesBankMetaLink[] Links { get; set; }
    }

    public class NorgesBankMetaLink
    {
        public string Rel { get; set; }
        public string Href { get; set; }
        public Uri Uri { get; set; }
    }

    public class NorgesBankReceiver
    {
        public string Id { get; set; }
    }

    public enum NorgesBankDimension { BaseCur, QuoteCur, Tenor };
}