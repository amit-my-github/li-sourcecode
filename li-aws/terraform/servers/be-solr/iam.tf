# BE-SOLR
resource "aws_iam_role" "be_solr" {
  name               = "LI-BE-SOLR-${upper(var.instance.env.names.short)}"
  description        = "IAM Role for LI-BE-SOLR ${var.instance.env.names.full}"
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
    tag-key     = "LI-BE-SOLR-${upper(var.instance.env.names.short)}"
    Environment = var.instance.env.names.name
  }
}

resource "aws_iam_role_policy_attachment" "ssm_core" {
  role       = aws_iam_role.be_solr.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonSSMManagedInstanceCore"
}

resource "aws_iam_instance_profile" "be_solr" {
  name = aws_iam_role.be_solr.name
  role = aws_iam_role.be_solr.name
}
