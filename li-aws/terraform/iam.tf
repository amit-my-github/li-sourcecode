# PING FEDERATE
data "aws_iam_policy_document" "instance_assume_role_policy" {
  statement {
    actions = ["sts:AssumeRole"]

    principals {
      type        = "Service"
      identifiers = ["ec2.amazonaws.com"]
    }
  }
}

resource "aws_iam_role" "ping_federate" {
  name               = "LI-PING-FEDERATE-${upper(var.env.names.short)}"
  description        = "IAM Role for LI-PING-FEDERATE ${var.env.names.full}"
  assume_role_policy = data.aws_iam_policy_document.instance_assume_role_policy.json

  inline_policy {
    name = "PF_DYNAMODB"

    policy = jsonencode({
      Version = "2012-10-17"
      Statement = [
        {
          Action = [
            "dynamodb:PutItem",
            "dynamodb:Query",
            "dynamodb:GetItem"
          ]
          Effect = "Allow"
          Resource = [
            "arn:aws:dynamodb:*:*:table/PingFederateAccessGrants",
            "arn:aws:dynamodb:*:*:table/PingFederateAccessGrants/index/*",
          ]
        },
      ]
    })
  }

  tags = {
    tag-key     = "LI-PING-FEDERATE-${upper(var.env.names.short)}"
    Environment = var.env.names.full
  }
}

resource "aws_iam_instance_profile" "ping_federate" {
  name = aws_iam_role.ping_federate.name
  role = aws_iam_role.ping_federate.name
}
# SSM
resource "aws_iam_role_policy_attachment" "ssm_core" {
  role       = aws_iam_role.ping_federate.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonSSMManagedInstanceCore"
}
