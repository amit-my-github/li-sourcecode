resource "aws_elasticache_subnet_group" "ec-subnet" {
  name       = var.elasticache.subnet_group_name
  subnet_ids = flatten([var.elasticache.subnet_ids])
}

resource "aws_elasticache_cluster" "elasticache_cluster" {

  cluster_id           = var.elasticache.cluster_id
  engine               = var.elasticache.engine
  node_type            = var.elasticache.node_type
  num_cache_nodes      = var.elasticache.num_cache_nodes
  parameter_group_name = var.elasticache.parameter_group_name
  port                 = var.elasticache.port
  subnet_group_name    = aws_elasticache_subnet_group.ec-subnet.name
  security_group_ids   = var.elasticache.security_group_ids

}

resource "aws_ssm_parameter" "ssm_parameter" {

  name        = "/${var.elasticache.names.short}/endpoints/${var.elasticache.name}"
  description = "endpoint for elasticache: ${var.elasticache.name}"
  type        = "String"
  value       = replace(aws_elasticache_cluster.elasticache_cluster.cluster_address, "", "")
  overwrite   = true

  tags = {
    Environment = var.elasticache.names.full
    Name        = var.elasticache.name
  }

}
