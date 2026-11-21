using LiveSplit.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace LiveSplit.SpeedGuidesLive;

[XmlRoot("Guide")]
[XmlInclude(typeof(Guide))]
public class Guide
{
    public delegate void GuideSavedEventHandler(Guide guide);
    public static GuideSavedEventHandler GuideSavedEvent { get; set; }

    public class Split
    {
        [XmlElement("Name")]
        public virtual string Name { get; set; }
        private string _note;
        [XmlElement("Note")]
        public string Note {
            get
            {
                if (_note is null)
                {
                    return "";
                }

                return _note;
            }
            set
            {
                _note = value;
            }
        }

        public Split(string name, string note = "")
        {
            Name = name;
            Note = note;
        }

        // xml のために必要
        public Split()
        {
        }
    }

    public class Phase : Split
    {
        public override string Name
        {
            get
            {
                return TimerPhase.ToString();
            }
            set
            {
                Enum.TryParse(value,out TimerPhase);
            }
        }

        [XmlIgnore]
        public TimerPhase TimerPhase;

        public Phase(TimerPhase phase, string note = "")
        {
            TimerPhase = phase;
            Note = note;
        }

        // xml のために必要
        public Phase()
        {
        }
    }

    [XmlArray("Splits")]
    [XmlArrayItem("Split")]
    public List<Split> Splits = [];
    [XmlArray("Phases")]
    [XmlArrayItem("Phase")]
    public List<Phase> Phases = [];
    [XmlElement("Name")]
    public string Name = "";
    [XmlElement("Category")]
    public string Category = "";

    public Guide()
    {
    }

    public static string SplitsPathToGuidePath(string splitsPath)
    {
        string guidePath = splitsPath;
        guidePath = Path.GetDirectoryName(guidePath) + "/" + Path.GetFileNameWithoutExtension(splitsPath) + ".sgl";
        return guidePath;
    }

    public static string NormalizeNewlinesForString(string text)
    {
        string temp = text.Replace("\r\n", "\n");
        return temp       .Replace("\n", "\r\n");
    }

    public static string NormalizeNewlinesForXml(string text)
    {
        string temp = text.Replace("\n", "\r\n");
        return temp       .Replace("\r\n", "\n");
    }

    public static Guide Load(string splitsPath)
    {
        // Get the guide path from the splits path
        string guidePath = SplitsPathToGuidePath(splitsPath);
        if (0 == guidePath.Length || guidePath == splitsPath)
        {
            return null;
        }

        try
        {
            // Make sure the file exists
            if (!File.Exists(guidePath))
            {
                return null;
            }

            // Load the document
            XmlDocument xmlDocument = new();
            xmlDocument.Load(guidePath);

            string xmlString = xmlDocument.OuterXml;
            // Please.. don't ask why I'm checking for this...
            //  Address a deprecated XMLRoot name
            string deprecatedXMLRoot = "PersonenListe";
            if (xmlDocument.DocumentElement.Name == deprecatedXMLRoot)
				{
                // First
                int indexToModify = xmlString.IndexOf(deprecatedXMLRoot);
                xmlString = xmlString.Remove(indexToModify, deprecatedXMLRoot.Length);
                xmlString = xmlString.Insert(indexToModify, "Guide");
                // Last
                indexToModify = xmlString.LastIndexOf(deprecatedXMLRoot);
                xmlString = xmlString.Remove(indexToModify, deprecatedXMLRoot.Length);
                xmlString = xmlString.Insert(indexToModify, "Guide");
            }

            // Deserialize the Guide
            XmlSerializer serializer = new(typeof(Guide));
            using (var stream = new StringReader(xmlString))
            using (var reader = XmlReader.Create(stream))
            {
                Guide guide = (Guide)serializer.Deserialize(reader);

                reader.Close();
                stream.Close();

                // To normalize newlines
                foreach (Split split in guide.Splits)
                {
                    split.Note = NormalizeNewlinesForString(split.Note);
                }
                foreach (Phase phase in guide.Phases)
                {
                    phase.Note = NormalizeNewlinesForString(phase.Note);
                }

                return guide;
            }
        }
        catch (System.Exception e)
        {
            Console.WriteLine("Failed to load the guide... Error: " + e.Message);
        }

        return null;
    }

    public void Save(string splitsPath)
    {
        // Get the guide path from the splits path
        string guidePath = SplitsPathToGuidePath(splitsPath);
        // Make sure the path is valid
        if (0 == guidePath.Length || guidePath == splitsPath)
        {
            return;
        }

        bool success = true;
        // To normalize newlines
        foreach (Split split in Splits)
        {
            split.Note = NormalizeNewlinesForXml(split.Note);
        }
        foreach (Phase phase in Phases)
        {
            phase.Note = NormalizeNewlinesForXml(phase.Note);
        }

        try
        {
            // Deserialize the guide
            XmlSerializer serializer = new(typeof(Guide));
            using MemoryStream stream = new();
            serializer.Serialize(stream, this);
            stream.Position = 0;

            XmlDocument xmlDocument = new();
            xmlDocument.Load(stream);
            xmlDocument.Save(guidePath);

            stream.Close();
        }
        catch(System.Exception e)
        {
            Console.WriteLine("Failed to save the guide... Error: " + e.Message);
            success = false;
        }

        // To normalize newlines
        foreach (Split split in Splits)
        {
            split.Note = NormalizeNewlinesForString(split.Note);
        }
        foreach (Phase phase in Phases)
        {
            phase.Note = NormalizeNewlinesForString(phase.Note);
        }

        // If this was a success then publish an event
        if (success && null != GuideSavedEvent)
        {
            GuideSavedEvent.Invoke(this);
        }
    }
}
