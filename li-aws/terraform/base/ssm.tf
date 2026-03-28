resource "aws_ssm_parameter" "bitbucket_key" {
  name        = "/${var.env.names.short}/bitbucket_key"
  description = "Bastion Private key for bitbucket"
  type        = "SecureString"
  value       = tls_private_key.bitbucket_key.private_key_pem
  tags = {
    Environment = var.env.names.full
  }
}
resource "aws_ssm_parameter" "bastion_key" {
  name        = "/${var.env.names.short}/bastion_key"
  description = "Bastion Private key"
  type        = "SecureString"
  value       = tls_private_key.bastion_key.private_key_pem
  tags = {
    Environment = var.env.names.full
  }
}
resource "aws_ssm_parameter" "time_zone_windows" {
  name        = "/${var.env.names.short}/time_zone_windows"
  description = "Timezone used by Windows and RDS MSSQL"
  type        = "String"
  value       = "W. Europe Standard Time"
  tags = {
    Environment = var.env.names.full
  }
}
# SES
resource "aws_ssm_parameter" "ses_smtp_password" {
  name        = "/${var.env.names.short}/users/fe/ses/password"
  description = "ses smtp password"
  type        = "SecureString"
  value       = aws_iam_access_key.ses_smtp.ses_smtp_password_v4
  overwrite   = true

  tags = {
    Environment = var.env.names.full
  }
}
resource "aws_ssm_parameter" "ses_smtp_user" {
  name        = "/${var.env.names.short}/users/fe/ses/user"
  description = "ses secret"
  type        = "SecureString"
  value       = aws_iam_access_key.ses_smtp.id
  overwrite   = true

  tags = {
    Environment = var.env.names.full
  }
}
