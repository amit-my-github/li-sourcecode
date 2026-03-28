resource "aws_iam_user" "ses_smtp" {
  name = "ses-smtp-user"
}

resource "aws_iam_user_policy" "ses_smtp" {
  name   = "AmazonSesSendingAccess"
  user   = aws_iam_user.ses_smtp.name
  policy = <<EOF
{
    "Version": "2012-10-17",
    "Statement": [
        {
            "Effect": "Allow",
            "Action": "ses:SendRawEmail",
            "Resource": "*"
        }
    ]
}
EOF
}

resource "aws_iam_access_key" "ses_smtp" {
  user = aws_iam_user.ses_smtp.name
  # pgp_key = var.pgp_key
}
