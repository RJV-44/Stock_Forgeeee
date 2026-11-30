<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="Stock_Forgeeee.Account.ForgotPassword" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Forgot Password - StockForge</title>
    
    <!-- Google Fonts & Bootstrap Icons -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css">
    
    <style>
        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
            font-family: 'Inter', -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif;
        }
        body {
            background-color: #F8FAFC;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 24px;
        }
        .login-card {
            background: #FFFFFF;
            border: 1px solid #E2E8F0;
            border-radius: 12px;
            width: 100%;
            max-width: 960px;
            min-height: 540px;
            display: grid;
            grid-template-columns: 42% 58%;
            overflow: hidden;
            box-shadow: 0 4px 20px -2px rgba(0, 0, 0, 0.05);
        }
        @media (max-width: 768px) {
            .login-card {
                grid-template-columns: 1fr;
            }
            .left-panel {
                display: none;
            }
        }
        .left-panel {
            background-color: #E8F7ED;
            padding: 40px;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }
        .logo-wrap {
            display: flex;
            align-items: center;
            gap: 10px;
            text-decoration: none;
        }
        .logo-icon {
            width: 28px;
            height: 28px;
            background: #006C44;
            border-radius: 6px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #FFFFFF;
            font-size: 15px;
        }
        .logo-text {
            font-size: 20px;
            font-weight: 700;
            color: #111827;
        }
        .left-title {
            font-size: 20px;
            font-weight: 700;
            color: #111827;
            line-height: 1.35;
            margin-top: 24px;
            max-width: 280px;
        }
        .right-panel {
            padding: 56px 64px;
            display: flex;
            flex-direction: column;
            justify-content: center;
        }
        .form-header h1 {
            font-size: 22px;
            font-weight: 700;
            color: #111827;
            margin-bottom: 8px;
        }
        .form-header p {
            font-size: 13.5px;
            color: #6B7280;
            line-height: 1.45;
            margin-bottom: 28px;
            max-width: 400px;
        }
        .input-group {
            margin-bottom: 24px;
        }
        .input-label {
            display: block;
            font-size: 12px;
            font-weight: 600;
            color: #374151;
            margin-bottom: 6px;
        }
        .form-input {
            width: 100%;
            height: 42px;
            padding: 8px 14px;
            border: 1px solid #D1D5DB;
            border-radius: 6px;
            font-size: 13.5px;
            color: #111827;
            outline: none;
            transition: border-color 0.15s;
        }
        .form-input:focus {
            border-color: #3DA86F;
        }
        .btn-submit {
            width: 100%;
            height: 42px;
            background: #3DA86F;
            border: none;
            border-radius: 6px;
            color: #FFFFFF;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            transition: background 0.15s;
        }
        .btn-submit:hover {
            background: #349460;
        }
        .bottom-link {
            text-align: center;
            margin-top: 24px;
            font-size: 13px;
        }
        .bottom-link a {
            color: #4B5563;
            text-decoration: none;
            font-weight: 500;
            display: inline-flex;
            align-items: center;
            gap: 6px;
        }
        .bottom-link a:hover {
            color: #111827;
        }
        .auth-alert-danger {
            background: #FEF2F2 !important;
            border-color: #FECACA !important;
            color: #B91C1C !important;
        }
        .auth-alert-success {
            background: #EAF8EF !important;
            border-color: #BBF7D0 !important;
            color: #15803D !important;
        }
        .otp-input {
            letter-spacing: 6px;
            font-size: 20px;
            text-align: center;
            font-weight: 700;
        }
        .step-badge {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            background: #E8F7ED;
            color: #006C44;
            font-size: 11px;
            font-weight: 700;
            padding: 4px 10px;
            border-radius: 9999px;
            margin-bottom: 12px;
            text-transform: uppercase;
        }
        .hint-text {
            font-size: 11.5px;
            color: #6B7280;
            margin-top: 4px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-card">
            <!-- Left Panel (Matching Screenshot 4) -->
            <div class="left-panel">
                <div>
                    <a href="<%= ResolveUrl("~/Landing.aspx") %>" class="logo-wrap">
                        <div class="logo-icon">
                            <i class="bi bi-box-seam-fill"></i>
                        </div>
                        <span class="logo-text">StockForge</span>
                    </a>
                    <h2 class="left-title">
                        Simple inventory management for your hardware business.
                    </h2>
                </div>

                <!-- Vector Illustration matching Figma -->
                <div style="display: flex; justify-content: center; align-items: center; margin: 30px 0;">
                    <svg width="240" height="200" viewBox="0 0 240 200" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <!-- Ground line -->
                        <line x1="20" y1="185" x2="220" y2="185" stroke="#94A3B8" stroke-width="1.2" stroke-linecap="round"/>
                        
                        <!-- Box 1 (Bottom Left tall box) -->
                        <rect x="35" y="115" width="48" height="70" fill="#E2E8F0" stroke="#64748B" stroke-width="1.2"/>
                        <polygon points="35,115 59,102 83,115" fill="#CBD5E1" stroke="#64748B" stroke-width="1.2"/>
                        <rect x="55" y="122" width="8" height="15" fill="#94A3B8" opacity="0.6"/>

                        <!-- Box 2 (Standing Middle Left box - CPU) -->
                        <rect x="44" y="78" width="40" height="46" fill="#EEF2F6" stroke="#64748B" stroke-width="1.2"/>
                        <polygon points="44,78 64,68 84,78" fill="#E2E8F0" stroke="#64748B" stroke-width="1.2"/>
                        <text x="54" y="97" font-family="'Inter', sans-serif" font-size="9" font-weight="700" fill="#475569">CPU</text>

                        <!-- Box 3 (Top Middle box - CPU with circuit/chip) -->
                        <rect x="86" y="65" width="40" height="42" fill="#DCFCE7" stroke="#4ADE80" stroke-width="1.2"/>
                        <polygon points="86,65 106,55 126,65" fill="#BBF7D0" stroke="#4ADE80" stroke-width="1.2"/>
                        <rect x="99" y="75" width="14" height="14" rx="2" fill="#FFFFFF" stroke="#16A34A" stroke-width="1"/>
                        <text x="101" y="85" font-family="'Inter', sans-serif" font-size="6" font-weight="700" fill="#16A34A">CPU</text>

                        <!-- Box 4 (Middle RAM box) -->
                        <rect x="86" y="107" width="46" height="36" fill="#F8FAFC" stroke="#64748B" stroke-width="1.2"/>
                        <text x="91" y="121" font-family="'Inter', sans-serif" font-size="8" font-weight="700" fill="#475569">RAM</text>
                        <rect x="113" y="110" width="10" height="30" rx="1" fill="#DCFCE7" stroke="#16A34A" stroke-width="0.8"/>
                        <rect x="115" y="114" width="6" height="3" fill="#16A34A"/>
                        <rect x="115" y="120" width="6" height="3" fill="#16A34A"/>
                        <rect x="115" y="126" width="6" height="3" fill="#16A34A"/>

                        <!-- Box 5 (Bottom Large Green box - GPU) -->
                        <rect x="80" y="143" width="65" height="42" fill="#DCFCE7" stroke="#4ADE80" stroke-width="1.2"/>
                        <polygon points="80,143 112,130 145,143" fill="#BBF7D0" stroke="#4ADE80" stroke-width="1.2"/>
                        <text x="96" y="169" font-family="'Inter', sans-serif" font-size="12" font-weight="700" fill="#16A34A">GPU</text>
                        <rect x="124" y="161" width="14" height="6" rx="1" fill="#FFFFFF" stroke="#16A34A" stroke-width="0.8"/>

                        <!-- Checklist on the right -->
                        <rect x="142" y="72" width="7" height="7" rx="1" fill="#FFFFFF" stroke="#64748B" stroke-width="0.8"/>
                        <path d="M143.5 75.5 L145 77 L147.5 73.5" stroke="#16A34A" stroke-width="1.2" fill="none" stroke-linecap="round"/>
                        <line x1="153" y1="75.5" x2="175" y2="75.5" stroke="#94A3B8" stroke-width="1.2" stroke-linecap="round"/>
                        <circle cx="184" cy="75.5" r="3" fill="#86EFAC" stroke="#22C55E" stroke-width="0.8"/>
                        <circle cx="192" cy="75.5" r="3" fill="#FDBA74" stroke="#F97316" stroke-width="0.8"/>

                        <rect x="142" y="84" width="7" height="7" rx="1" fill="#FFFFFF" stroke="#64748B" stroke-width="0.8"/>
                        <path d="M143.5 87.5 L145 89 L147.5 85.5" stroke="#16A34A" stroke-width="1.2" fill="none" stroke-linecap="round"/>
                        <line x1="153" y1="87.5" x2="175" y2="87.5" stroke="#94A3B8" stroke-width="1.2" stroke-linecap="round"/>
                        <circle cx="184" cy="87.5" r="3" fill="#86EFAC" stroke="#22C55E" stroke-width="0.8"/>
                        <circle cx="192" cy="87.5" r="3" fill="#FDBA74" stroke="#F97316" stroke-width="0.8"/>

                        <rect x="142" y="96" width="7" height="7" rx="1" fill="#FFFFFF" stroke="#64748B" stroke-width="0.8"/>
                        <path d="M143.5 99.5 L145 101 L147.5 97.5" stroke="#16A34A" stroke-width="1.2" fill="none" stroke-linecap="round"/>
                        <line x1="153" y1="99.5" x2="175" y2="99.5" stroke="#94A3B8" stroke-width="1.2" stroke-linecap="round"/>
                        <circle cx="192" cy="99.5" r="3" fill="#FDBA74" stroke="#F97316" stroke-width="0.8"/>

                        <rect x="142" y="108" width="7" height="7" rx="1" fill="#FFFFFF" stroke="#94A3B8" stroke-width="0.8"/>
                        <line x1="153" y1="111.5" x2="175" y2="111.5" stroke="#94A3B8" stroke-width="1.2" stroke-linecap="round"/>
                        <circle cx="184" cy="111.5" r="3" fill="#86EFAC" stroke="#22C55E" stroke-width="0.8"/>
                        <circle cx="192" cy="111.5" r="3" fill="#FDBA74" stroke="#F97316" stroke-width="0.8"/>
                    </svg>
                </div>

                <div></div>
            </div>

            <!-- Right Panel -->
            <div class="right-panel">
                <!-- Alert Feedback -->
                <asp:Panel ID="pnlAlert" runat="server" Visible="false" style="padding: 10px 14px; border-radius: 6px; margin-bottom: 20px; font-size: 13px; display: flex; align-items: center; gap: 8px;">
                    <i class="bi bi-info-circle-fill"></i>
                    <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
                </asp:Panel>

                <!-- STEP 1: Request OTP -->
                <asp:Panel ID="pnlStepEmail" runat="server">
                    <span class="step-badge"><i class="bi bi-shield-lock"></i> Step 1 of 2</span>
                    <div class="form-header">
                        <h1>Forgot Password?</h1>
                        <p>Enter your registered email address to receive a 6-digit verification code.</p>
                    </div>

                    <div class="input-group">
                        <label class="input-label" for="txtEmail">Email Address</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-input" placeholder="Enter your email" TextMode="Email"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ValidationGroup="EmailGroup" ErrorMessage="Email is required" EnableClientScript="false" ForeColor="#DC2626" Display="Dynamic" style="font-size: 12px; margin-top: 4px; display: block;"></asp:RequiredFieldValidator>
                    </div>

                    <asp:Button ID="btnSendOtp" runat="server" Text="Send Verification Code" ValidationGroup="EmailGroup" OnClick="btnSendOtp_Click" CssClass="btn-submit" />
                </asp:Panel>

                <!-- STEP 2: Enter OTP & New Password -->
                <asp:Panel ID="pnlStepReset" runat="server" Visible="false">
                    <span class="step-badge"><i class="bi bi-key-fill"></i> Step 2 of 2</span>
                    <div class="form-header">
                        <h1>Verify & Reset Password</h1>
                        <p>Enter the 6-digit OTP sent to <strong style="color: #111827;"><asp:Literal ID="litTargetEmail" runat="server"></asp:Literal></strong>.</p>
                    </div>

                    <div class="input-group" style="margin-bottom: 16px;">
                        <label class="input-label" for="txtOtp">6-Digit Verification Code</label>
                        <asp:TextBox ID="txtOtp" runat="server" CssClass="form-input otp-input" MaxLength="6" placeholder="000000" autocomplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvOtp" runat="server" ControlToValidate="txtOtp" ValidationGroup="ResetGroup" ErrorMessage="Verification code is required" EnableClientScript="false" ForeColor="#DC2626" Display="Dynamic" style="font-size: 12px; margin-top: 4px; display: block;"></asp:RequiredFieldValidator>
                    </div>

                    <div class="input-group" style="margin-bottom: 16px;">
                        <label class="input-label" for="txtNewPassword">New Password</label>
                        <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-input" TextMode="Password" placeholder="Enter new password"></asp:TextBox>
                        <div class="hint-text">Minimum 8 characters with upper, lower, number, and special character.</div>
                        <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword" ValidationGroup="ResetGroup" ErrorMessage="New password is required" EnableClientScript="false" ForeColor="#DC2626" Display="Dynamic" style="font-size: 12px; margin-top: 4px; display: block;"></asp:RequiredFieldValidator>
                    </div>

                    <div class="input-group" style="margin-bottom: 24px;">
                        <label class="input-label" for="txtConfirmPassword">Confirm New Password</label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-input" TextMode="Password" placeholder="Re-enter new password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword" ValidationGroup="ResetGroup" ErrorMessage="Please confirm your password" EnableClientScript="false" ForeColor="#DC2626" Display="Dynamic" style="font-size: 12px; margin-top: 4px; display: block;"></asp:RequiredFieldValidator>
                    </div>

                    <asp:Button ID="btnVerifyAndReset" runat="server" Text="Reset Password" ValidationGroup="ResetGroup" OnClick="btnVerifyAndReset_Click" CssClass="btn-submit" />

                    <div style="text-align: center; margin-top: 14px;">
                        <asp:LinkButton ID="btnResendOtp" runat="server" OnClick="btnResendOtp_Click" CausesValidation="false" style="font-size: 12.5px; color: #006C44; font-weight: 600; text-decoration: none;">
                            <i class="bi bi-arrow-repeat"></i> Resend Code or Change Email
                        </asp:LinkButton>
                    </div>
                </asp:Panel>

                <!-- Bottom Link -->
                <div class="bottom-link">
                    <a href="<%= ResolveUrl("~/Account/Login.aspx") %>">
                        <i class="bi bi-arrow-left"></i> Back to Login
                    </a>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
