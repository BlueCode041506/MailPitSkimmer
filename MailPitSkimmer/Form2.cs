using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MailPitSkimmer
{
    public partial class frmEdit : Form
    {
        public frmEdit()
        {
            InitializeComponent();
        }

        private void frmEdit_Load(object sender, EventArgs e)
        {
            RefreshTargets();
        }
        private void RefreshTargets()
        {
            lstTargets.Items.Clear();
            foreach (Target t in TargetStore.Targets)
            {
                lstTargets.Items.Add(t.Name + " | " + t.Email);
            }
        }
        private void RefreshKeywords()
        {
            lstKeywords.Items.Clear();
            if (lstTargets.SelectedIndex < 0) return;
            Target t = TargetStore.Targets[lstTargets.SelectedIndex];
            foreach (string k in t.Keywords)
            {
                lstKeywords.Items.Add(k);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text != "" && txtEmail.Text != "")
            {
                Target t = new Target();
                t.Name = txtName.Text;
                t.Email = txtEmail.Text;
                TargetStore.Targets.Add(t);
                TargetStore.Save();
                RefreshTargets();
                txtName.Clear();
                txtEmail.Clear();
            }
            else if (lstTargets.SelectedIndex >= 0 && txtKeyword.Text != "")
            {
                Target t = TargetStore.Targets[lstTargets.SelectedIndex];
                t.Keywords.Add(txtKeyword.Text);
                TargetStore.Save();
                txtKeyword.Clear();
                RefreshKeywords();
            }
        }

        private void lstTargets_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshKeywords();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstKeywords.SelectedIndex >= 0 && lstTargets.SelectedIndex >= 0)
            {
                Target t = TargetStore.Targets[lstTargets.SelectedIndex];
                t.Keywords.RemoveAt(lstKeywords.SelectedIndex);
                TargetStore.Save();
                RefreshKeywords();
            }
            else if (lstTargets.SelectedIndex >= 0)
            {
                TargetStore.Targets.RemoveAt(lstTargets.SelectedIndex);
                TargetStore.Save();
                RefreshTargets();
                RefreshKeywords();
            }
        }

        private void lstKeywords_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstKeywords.SelectedIndex >= 0)
            {
                txtKeyword.Text = lstKeywords.SelectedItem.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lstTargets.SelectedIndex >= 0 && lstKeywords.SelectedIndex >= 0 && txtKeyword.Text != "")
            {
                Target t = TargetStore.Targets[lstTargets.SelectedIndex];
                t.Keywords[lstKeywords.SelectedIndex] = txtKeyword.Text;
                TargetStore.Save();
                RefreshKeywords();
                txtKeyword.Clear();
            }
        }
    }
}
