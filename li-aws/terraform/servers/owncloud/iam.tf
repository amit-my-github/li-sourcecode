# OWNCLOUD
resource "aws_iam_role" "owncloud" {
  name               = "LI-OWNCLOUD-${upper(var.instance.env.names.short)}"
  description        = "IAM Role for LI-OWNCLOUD ${var.instance.env.names.full}"
  assume_role_policy = <<EOF
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Action": "sts:AssumeRole",
      "Principal": {
        "Service": "ec2.amazonaws.com"
      },
      "Effect": "Allow",
      "Sid": ""
    }
  ]
}
EOF

  tags = {
    tag-key     = "LI-OWNCLOUD-${upper(var.instance.env.names.short)}"
    Environment = var.instance.env.names.full
  }
}

resource "aws_iam_role_policy_attachment" "ssm_core" {
  role       = aws_iam_role.owncloud.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonSSMManagedInstanceCore"
}

resource "aws_iam_instance_profile" "owncloud" {
  name = aws_iam_role.owncloud.name
  role = aws_iam_role.owncloud.name
}
