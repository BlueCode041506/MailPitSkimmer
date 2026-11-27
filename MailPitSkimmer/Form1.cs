using System.Security.Policy;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.LinkLabel;
namespace MailPitSkimmer
{
    public partial class frmSkimmer : Form
    {
        private static readonly HttpClient client = new HttpClient(); // talks to MailPit
        public frmSkimmer()
        {
            InitializeComponent();
            TargetStore.Load();
        }

        private void lbSummary_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void frmSkimmer_Load(object sender, EventArgs e)
        {

        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string json = await client.GetStringAsync("http://localhost:8025/api/v1/messages");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            MailList? list = JsonSerializer.Deserialize<MailList>(json, options);
            rtbSummary.Clear();
            if (list == null) return;
            foreach (MailMessage m in list.Messages)
            {
                bool isTarget = TargetStore.Targets.Any(t => t.Email == m.From.Address);
                if (isTarget)
                {
                    rtbSummary.AppendText("Sender: " + m.From.Address + " | Reciever: " + m.To[0].Address + " | Name: " + m.From.Name + " | Date: " + m.Created + " | Snippet: " + m.Snippet + "\n");
                }
                }
            foreach (Target t in TargetStore.Targets)
            {
                foreach (string k in t.Keywords)
                {
                    int pos = 0;
                    while ((pos = rtbSummary.Find(k, pos, RichTextBoxFinds.None)) >= 0)
                    {
                        rtbSummary.SelectionStart = pos;
                        rtbSummary.SelectionLength = k.Length;
                        rtbSummary.SelectionFont = new System.Drawing.Font(rtbSummary.Font, FontStyle.Bold);
                        pos += k.Length;
                    }
                }
            }
            rtbSummary.SelectionLength = 0;
            //Sending Email | Receiving Email | Name | Date | Status
        }//btnSeaarch

        private void btnEdit_Click(object sender, EventArgs e)
        {
            new frmEdit().ShowDialog();
        }
    }

    //data holder. Mailpit returns JSON, this class reads it.
    public class MailMessage { 
        public string Subject { get; set; } = "";
        public string Snippet { get; set; } = "";
        public DateTime Created { get; set; }
        public MailPerson From { get; set; } = new();
        public List<MailPerson> To { get; set; } = new();
    }//Mail Message class

    //Mail pit puts the sender and reciver in a small nested object, Each has a name and address.
    public class MailPerson {
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
    }//Mail Person class

    //Mail pit wraps emails in an object with a messages list inside.
    public class MailList
    {
        public List<MailMessage> Messages { get; set; } = new();
    }//Mail List Class

    public class Target
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public List<string> Keywords { get; set; } = new();
    }//Target Class

    public static class TargetStore
    {
        public static List<Target> Targets = new();
        public static string FilePath = Path.Combine(AppContext.BaseDirectory, "targets.json");
        public static void Save()
        {
            string json = JsonSerializer.Serialize(Targets, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }
        public static void Load()
        {
            if (!File.Exists(FilePath)) return;
            try
            {
                string json = File.ReadAllText(FilePath);
                Targets = JsonSerializer.Deserialize<List<Target>>(json) ?? new();
            }
            catch (JsonException)
            {
                Targets = new();
            }
        }
    }//TargetStore Class
}
