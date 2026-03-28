# BE-CLS
resource "aws_iam_role" "be_cls" {
  name               = "LI-BE-CLS-${upper(var.eks_cluster.env.names.short)}"
  description        = "IAM Role for LI-BE-CLS ${var.eks_cluster.env.names.full}"
  assume_role_policy = <<EOF
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Action": "sts:AssumeRole",
      "Principal": {
        "Service": "eks.amazonaws.com"
      },
      "Effect": "Allow",
      "Sid": "LIEKSClusterAssumeRole"
    }
  ]
}
EOF

  tags = {
    Environment = var.eks_cluster.env.names.full
  }
}

resource "aws_iam_role_policy_attachment" "LIAmazonEKSClusterPolicy" {
  policy_arn = "arn:aws:iam::aws:policy/AmazonEKSClusterPolicy"
  role       = aws_iam_role.be_cls.name
}