using EducationApplication.App;
using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Share;
using Microsoft.Extensions.DependencyInjection;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace EducationApplication;
public partial class FrmLogin : System.Windows.Forms.Form
{
    private readonly IAuthRepository _auth;
    private readonly IBranchesRepository _branches;
    private readonly AppSession _session;
    public FrmLogin(IAuthRepository auth)
    {
        InitializeComponent();
        _auth = auth;
        _branches = Program.ServiceProvider.GetRequiredService<IBranchesRepository>();
        _session = Program.ServiceProvider.GetRequiredService<AppSession>();
        StyleUI();
        LoadData();
    }
    private void LoadData()
    {
        // Load cơ sở từ database (giả sử có 3 cơ sở)
        var coSoList = _branches.GetAll();
        cbCoSo.DataSource = coSoList;
        cbCoSo.DisplayMember = "BranchName";
        cbCoSo.ValueMember = "BranchId";
        cbCoSo.SelectedIndex = 0;   
    }
    private void StyleUI()
    {
        ShareUI.StyleButton(btnDangNhap);
        ShareUI.StyleButton(btnHuy);
        ShareUI.StyleTextbox(tbTaiKhoan);
        ShareUI.StyleTextbox(tbMatKhau);
        ShareUI.StyleComboBox(cbCoSo);
    }
    private void PreloadData(int branchId)
    {
        
    }
    private void btnHuy_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    private void btnDangNhap_Click(object sender, EventArgs e)
    {
        string user = tbTaiKhoan.Text.Trim();
        string pass = tbMatKhau.Text.Trim();

        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ User và Password");
            return;
        }

        int userID = _auth.Login(user, pass, ((Domain.Models.Branch)cbCoSo.SelectedItem).BranchId);
        if (userID != 0)
        {
            // Lấy session

            _session.UserId = userID;
            _session.UserName = user;

            // Lưu thông tin chi nhánh do người dùng chọn
            _session.BranchId = ((Domain.Models.Branch)cbCoSo.SelectedItem).BranchId;
            _session.BranchName = ((Domain.Models.Branch)cbCoSo.SelectedItem).BranchName;
            this.Hide();
            FrmMain mainForm = new FrmMain(_session);
            mainForm.ShowDialog();
            this.Close();
        }
        else
        {
            MessageBox.Show("Đăng nhập thất bại! Vui lòng kiểm tra lại tài khoản và mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            tbMatKhau.Text = string.Empty;
            tbTaiKhoan.Focus();
        }
    }

    private void label3_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Liên hệ bộ phân IT để được hỗ trợ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        tbTaiKhoan.Focus();
    }

    private void FrmLogin_Load(object sender, EventArgs e)
    {
        pictureBox1.Region = ShareUI.GetRoundedImagePictureBox(pictureBox1);
    }

    private void tbMatKhau_KeyPress(object sender, KeyPressEventArgs e)
    {
        if(e.KeyChar == (char)Keys.Enter)
        {
            btnDangNhap.PerformClick();
        }
    }
}
