using System.Drawing;
using System.Windows.Forms;

namespace ReciPro;

// 261213Ch 追加
partial class FormMcpSetup
{
    private System.ComponentModel.IContainer components;

    // 261213Ch 追加
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    // 261213Ch 追加
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMcpSetup));
        toolTip = new ToolTip(components);
        client0 = new Label();
        status0 = new Label();
        add0 = new Button();
        remove0 = new Button();
        client1 = new Label();
        status1 = new Label();
        add1 = new Button();
        remove1 = new Button();
        client2 = new Label();
        status2 = new Label();
        add2 = new Button();
        remove2 = new Button();
        labelChanges = new Label();
        preview = new TextBox();
        notice = new Label();
        cloud = new Label();
        help = new Button();
        apply = new Button();
        close = new Button();
        SuspendLayout();
        // client0
        client0.Name = "client0";
        client0.Location = new Point(8, 6); // 261217Cl 変更 旧 (18, 14)
        client0.Size = new Size(104, 23); // 261217Cl 変更 旧 (143, 33)
        client0.TextAlign = ContentAlignment.MiddleLeft;
        resources.ApplyResources(client0, "client0");
        Controls.Add(client0);
        // status0
        status0.Name = "status0";
        status0.Location = new Point(114, 6); // 261217Cl 変更 旧 (164, 14)
        status0.Size = new Size(194, 23); // 261217Cl 変更 旧 (282, 33)
        status0.TextAlign = ContentAlignment.MiddleLeft;
        Controls.Add(status0);
        // add0
        add0.Name = "add0";
        add0.Location = new Point(310, 6); // 261217Cl 変更 旧 (448, 14)
        add0.Size = new Size(86, 23); // 261217Cl 変更 旧 (138, 33)
        resources.ApplyResources(add0, "add0");
        toolTip.SetToolTip(add0, resources.GetString("add0.ToolTip"));
        add0.TabIndex = 3;
        add0.Enabled = false;
        add0.Click += Preview_Click;
        Controls.Add(add0);
        // remove0
        remove0.Name = "remove0";
        remove0.Location = new Point(400, 6); // 261217Cl 変更 旧 (594, 14)
        remove0.Size = new Size(86, 23); // 261217Cl 変更 旧 (138, 33)
        resources.ApplyResources(remove0, "remove0");
        toolTip.SetToolTip(remove0, resources.GetString("remove0.ToolTip"));
        remove0.TabIndex = 4;
        remove0.Enabled = false;
        remove0.Click += Preview_Click;
        Controls.Add(remove0);
        // client1
        client1.Name = "client1";
        client1.Location = new Point(8, 32); // 261217Cl 変更 旧 (18, 53)
        client1.Size = new Size(104, 23); // 261217Cl 変更 旧 (143, 33)
        client1.TextAlign = ContentAlignment.MiddleLeft;
        resources.ApplyResources(client1, "client1");
        Controls.Add(client1);
        // status1
        status1.Name = "status1";
        status1.Location = new Point(114, 32); // 261217Cl 変更 旧 (164, 53)
        status1.Size = new Size(194, 23); // 261217Cl 変更 旧 (282, 33)
        status1.TextAlign = ContentAlignment.MiddleLeft;
        Controls.Add(status1);
        // add1
        add1.Name = "add1";
        add1.Location = new Point(310, 32); // 261217Cl 変更 旧 (448, 53)
        add1.Size = new Size(86, 23); // 261217Cl 変更 旧 (138, 33)
        resources.ApplyResources(add1, "add1");
        toolTip.SetToolTip(add1, resources.GetString("add1.ToolTip"));
        add1.TabIndex = 7;
        add1.Enabled = false;
        add1.Click += Preview_Click;
        Controls.Add(add1);
        // remove1
        remove1.Name = "remove1";
        remove1.Location = new Point(400, 32); // 261217Cl 変更 旧 (594, 53)
        remove1.Size = new Size(86, 23); // 261217Cl 変更 旧 (138, 33)
        resources.ApplyResources(remove1, "remove1");
        toolTip.SetToolTip(remove1, resources.GetString("remove1.ToolTip"));
        remove1.TabIndex = 8;
        remove1.Enabled = false;
        remove1.Click += Preview_Click;
        Controls.Add(remove1);
        // client2
        client2.Name = "client2";
        client2.Location = new Point(8, 58); // 261217Cl 変更 旧 (18, 92)
        client2.Size = new Size(104, 23); // 261217Cl 変更 旧 (143, 33)
        client2.TextAlign = ContentAlignment.MiddleLeft;
        resources.ApplyResources(client2, "client2");
        Controls.Add(client2);
        // status2
        status2.Name = "status2";
        status2.Location = new Point(114, 58); // 261217Cl 変更 旧 (164, 92)
        status2.Size = new Size(194, 23); // 261217Cl 変更 旧 (282, 33)
        status2.TextAlign = ContentAlignment.MiddleLeft;
        Controls.Add(status2);
        // add2
        add2.Name = "add2";
        add2.Location = new Point(310, 58); // 261217Cl 変更 旧 (448, 92)
        add2.Size = new Size(86, 23); // 261217Cl 変更 旧 (138, 33)
        resources.ApplyResources(add2, "add2");
        toolTip.SetToolTip(add2, resources.GetString("add2.ToolTip"));
        add2.TabIndex = 11;
        add2.Enabled = false;
        add2.Click += Preview_Click;
        Controls.Add(add2);
        // remove2
        remove2.Name = "remove2";
        remove2.Location = new Point(400, 58); // 261217Cl 変更 旧 (594, 92)
        remove2.Size = new Size(86, 23); // 261217Cl 変更 旧 (138, 33)
        resources.ApplyResources(remove2, "remove2");
        toolTip.SetToolTip(remove2, resources.GetString("remove2.ToolTip"));
        remove2.TabIndex = 12;
        remove2.Enabled = false;
        remove2.Click += Preview_Click;
        Controls.Add(remove2);
        // labelChanges
        labelChanges.Name = "labelChanges";
        labelChanges.Location = new Point(8, 86); // 261217Cl 変更 旧 (18, 135)
        labelChanges.Size = new Size(478, 16); // 261217Cl 変更 旧 (710, 26)
        labelChanges.TextAlign = ContentAlignment.MiddleLeft;
        resources.ApplyResources(labelChanges, "labelChanges");
        Controls.Add(labelChanges);
        // preview
        preview.Name = "preview";
        preview.Location = new Point(8, 103); // 261217Cl 変更 旧 (20, 164)
        preview.Size = new Size(478, 88); // 261217Cl 変更 旧 (710, 127)
        toolTip.SetToolTip(preview, resources.GetString("preview.ToolTip"));
        preview.TabIndex = 14;
        preview.Multiline = true;
        preview.ReadOnly = true;
        preview.ScrollBars = ScrollBars.Vertical;
        resources.ApplyResources(preview, "preview");
        Controls.Add(preview);
        // notice
        notice.Name = "notice";
        notice.Location = new Point(8, 194); // 261217Cl 変更 旧 (18, 295)
        notice.Size = new Size(478, 38); // 261217Cl 変更 旧 (714, 33)
        notice.TextAlign = ContentAlignment.MiddleLeft;
        Controls.Add(notice);
        // cloud
        cloud.Name = "cloud";
        cloud.Location = new Point(8, 232); // 261217Cl 変更 旧 (18, 331)
        cloud.Size = new Size(478, 16); // 261217Cl 変更 旧 (714, 30)
        cloud.TextAlign = ContentAlignment.MiddleLeft;
        resources.ApplyResources(cloud, "cloud");
        Controls.Add(cloud);
        // help
        help.Name = "help";
        help.Location = new Point(8, 252); // 261217Cl 変更 旧 (18, 374)
        help.Size = new Size(86, 25); // 261217Cl 変更 旧 (138, 34)
        resources.ApplyResources(help, "help");
        toolTip.SetToolTip(help, resources.GetString("help.ToolTip"));
        help.TabIndex = 17;
        help.Click += Help_Click;
        Controls.Add(help);
        // apply
        apply.Name = "apply";
        apply.Location = new Point(310, 252); // 261217Cl 変更 旧 (448, 374)
        apply.Size = new Size(86, 25); // 261217Cl 変更 旧 (138, 34)
        resources.ApplyResources(apply, "apply");
        toolTip.SetToolTip(apply, resources.GetString("apply.ToolTip"));
        apply.TabIndex = 18;
        apply.Enabled = false;
        apply.Click += Apply_Click;
        Controls.Add(apply);
        // close
        close.Name = "close";
        close.Location = new Point(400, 252); // 261217Cl 変更 旧 (594, 374)
        close.Size = new Size(86, 25); // 261217Cl 変更 旧 (138, 34)
        resources.ApplyResources(close, "close");
        toolTip.SetToolTip(close, resources.GetString("close.ToolTip"));
        close.TabIndex = 19;
        close.DialogResult = DialogResult.Cancel;
        close.Click += Close_Click;
        Controls.Add(close);
        // FormMcpSetup
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(494, 283); // 261217Cl 変更 旧 (750, 426)。作者「スカスカで逆に見にくい。ぎゅっと小さく」。案内の欄はポータブル版の OneDrive の一文で 2 行になる
        CancelButton = close;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormMcpSetup";
        StartPosition = FormStartPosition.CenterScreen;
        resources.ApplyResources(this, "$this");
        ResumeLayout(false);
        PerformLayout();
    }

    private ToolTip toolTip;
    private Label client0;
    private Label status0;
    private Button add0;
    private Button remove0;
    private Label client1;
    private Label status1;
    private Button add1;
    private Button remove1;
    private Label client2;
    private Label status2;
    private Button add2;
    private Button remove2;
    private Label labelChanges;
    private TextBox preview;
    private Label notice;
    private Label cloud;
    private Button help;
    private Button apply;
    private Button close;
}
