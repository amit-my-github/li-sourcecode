# MEMCACHED
# LEGI-10103
resource "aws_elasticache_parameter_group" "li_memcached" {
  name   = "li-memcached"
  family = "memcached1.6"

  parameter {
    name  = "max_item_size"
    value = "15728640"
  }

}

module "elasticache" {
  source = "../modules/elasticache"

  elasticache = {
    name                 = "fe-elasticache"
    names                = var.env.names
    cluster_id           = var.env.elasticache.cluster_id
    engine               = "memcached"
    node_type            = "cache.t3.micro"
    num_cache_nodes      = 2
    parameter_group_name = "li-memcached"
    port                 = 11211
    subnet_group_name    = upper("fe-cache-subnet-${var.env.names.short}")
    subnet_ids           = var.env.subnets.bke
    security_group_name  = upper("fe-elasticache-sg-${var.env.names.short}")
    security_group_ids   = [module.sg_elasticache.id]
  }
}
