resource "aws_eks_cluster" "be_cls" {
  name = "be-cls-${var.eks_cluster.env.names.short}"
  role_arn = aws_iam_role.be_cls.arn

  vpc_config {
    subnet_ids           = var.eks_cluster.env.subnets.private
  }

  tags = {
    Environment                = var.eks_cluster.env.names.full
  }

  depends_on = [
    aws_iam_role_policy_attachment.LIAmazonEKSClusterPolicy
  ]
}