using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace RubyAdventure.Credits
{
    [CreateAssetMenu(fileName = "CreditsData", menuName = "Credits/Credits Data")]
    public class CreditsData : ScriptableObject
    {
        [SerializeField] private string title;
        [SerializeField] private string subtitle;
        [SerializeField] private List<CreditsSection> sections = new List<CreditsSection>();

        public string Title
        {
            get => title;
            set => title = value;
        }

        public string Subtitle
        {
            get => subtitle;
            set => subtitle = value;
        }

        public List<CreditsSection> Sections => sections;

        public string BuildRichText()
        {
            StringBuilder builder = new StringBuilder(512);

            if (!string.IsNullOrWhiteSpace(title))
            {
                builder.Append("<size=64><b>").Append(title.Trim()).Append("</b></size>\n\n");
            }

            if (!string.IsNullOrWhiteSpace(subtitle))
            {
                builder.Append("<size=30>").Append(subtitle.Trim()).Append("</size>\n\n\n");
            }

            if (sections != null)
            {
                foreach (CreditsSection section in sections)
                {
                    if (section == null) continue;

                    bool hasHeading = !string.IsNullOrWhiteSpace(section.Heading);
                    bool hasNames = !string.IsNullOrWhiteSpace(section.Names);
                    if (!hasHeading && !hasNames) continue;

                    if (hasHeading)
                    {
                        builder.Append("<size=40><b>").Append(section.Heading.Trim()).Append("</b></size>\n");
                    }

                    if (hasNames)
                    {
                        builder.Append("<size=32>").Append(section.Names.Trim()).Append("</size>\n");
                    }

                    builder.Append('\n');
                }
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
    }

    [Serializable]
    public class CreditsSection
    {
        [SerializeField] private string heading;
        [SerializeField, TextArea(2, 6)] private string names;

        public CreditsSection()
        {
        }

        public CreditsSection(string heading, string names)
        {
            this.heading = heading;
            this.names = names;
        }

        public string Heading
        {
            get => heading;
            set => heading = value;
        }

        public string Names
        {
            get => names;
            set => names = value;
        }
    }
}
