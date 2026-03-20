using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace TeltonikaTask
{
    [XmlRoot("config", IsNullable = false)]
    public class Config
    {
        public Version version = new Version();
        [XmlArray("person")]
        [XmlArrayItem("acc")]
        public List<Account> accounts;
        public Uptime uptime = new Uptime();
        
        public bool ParseXML(XDocument xdoc)
        {
            var root = xdoc.Root;

            var versionElement = root.Element("version");
            version.value = versionElement.Value;
            version.type = (string)versionElement.Attribute("type");

            if(uint.TryParse(root.Element("uptime").Value, out var uintRes))
            {
                uptime.value = uintRes;
                uptime.type = "int";
            }
            else if (ulong.TryParse(root.Element("uptime").Value, out ulong ulongRes))
            {
                uptime.value = ulongRes;
                uptime.type = "long";
            }
            else
            {
                return false;
            }

            accounts = new List<Account>();
            foreach (var c in xdoc.Descendants("acc"))
            {
                var acc = new Account();
                acc.id = (int)c.Attribute("id");
                acc.enabled = (int)c.Attribute("enabled");
                acc.username = (string)c.Element("user_name");

                var passwordElement = c.Element("password");
                acc.password = new Password();
                bool success = Enum.TryParse<Password.PasswordType>(
                    ((string)passwordElement.Attribute("type")).ToLower(),
                    out var result);

                acc.password.type = success ? result : Password.PasswordType.plaintext; 
                acc.password.value = passwordElement.Value;

                accounts.Add(acc);
            }

            return true;
        }
    }

    public class Version
    {
        [XmlAttribute]
        public string type;
        [XmlText]
        public string value;
    }

    [XmlRoot("acc")]
    public class Account
    {
        [XmlAttribute]
        public int id;
        [XmlAttribute()]
        public int enabled;

        [XmlIgnore]
        public bool Enabled
        {
            get
            {
                return enabled == 1;
            }
            set
            {
                enabled = value ? 1 : 0;
            }
        }
        [XmlElement("user_name")]
        public string username;
        public Password password = new Password();
        
    }

    public class Password
    {
        public enum PasswordType
        {
            plaintext = 0,
            encoded = 1,
        }

        [XmlAttribute]
        public PasswordType type;
        [XmlText]
        public string value;
    }

    public class Uptime
    {
        [XmlAttribute]
        public string type;
        [XmlText]
        public ulong value;
    }
}
