# ASSSUME ROLE POLICY
data "aws_iam_policy_document" "instance_assume_role_policy" {
  statement {
    actions = ["sts:AssumeRole"]

    principals {
      type        = "Service"
      identifiers = ["ec2.amazonaws.com"]
    }
  }
}

# 
# https://jira.wolterskluwer.io/jira/browse/INFRA-1177
#
resource "aws_iam_role" "li_fe_www" {
  name               = "LI-FE-WWW-${upper(var.instance.env.names.short)}"
  description        = "IAM Role FE WebServers ${var.instance.env.names.full}"
  assume_role_policy = data.aws_iam_policy_document.instance_assume_role_policy.json

  inline_policy {
    name = "DOTNET_CORE"

    policy = jsonencode({
      Version = "2012-10-17"
      Statement = [
        {
          Action = [
            "ssm:PutParameter",
            "ssm:GetParametersByPath"
          ]
          Effect = "Allow"
          Resource = ["*",
          ]
        },
      ]
    })
  }

  tags = {
    tag-key     = "LI-FE-WWW-${upper(var.instance.env.names.short)}"
    Environment = var.instance.env.names.full
  }
}

resource "aws_iam_instance_profile" "li_fe_www" {
  name = aws_iam_role.li_fe_www.name
  role = aws_iam_role.li_fe_www.name
}
# SSM
resource "aws_iam_role_policy_attachment" "ssm_core" {
  role       = aws_iam_role.li_fe_www.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonSSMManagedInstanceCore"
}
