# FE-BATCH
resource "aws_iam_role" "fe_batch" {
  name               = "LI-FE-BATCH-${upper(var.instance.env.names.short)}"
  description        = "IAM Role for LI-FE-BATCH ${var.instance.env.names.full}"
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
    tag-key     = "LI-FE-BATCH-${upper(var.instance.env.names.short)}"
    Environment = var.instance.env.names.full
  }
}

resource "aws_iam_role_policy_attachment" "ssm_core" {
  role       = aws_iam_role.fe_batch.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonSSMManagedInstanceCore"
}

resource "aws_iam_instance_profile" "fe_batch" {
  name = aws_iam_role.fe_batch.name
  role = aws_iam_role.fe_batch.name
}

