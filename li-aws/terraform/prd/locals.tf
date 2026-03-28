locals {
  #
  # LOADBALANCERS
  alb                = module.alb
  alb_listener_https = module.alb_listener_https
  alb_int_name       = "alb-int"
  #
  # DATABASES
  owncloud = {
    db_subnets = var.env.subnets.cre
  }
  wordpress = {
    db_subnets = var.env.subnets.cre
  }
  #
  #
  volume_ids_owncloud = "{ 1: 'vol-07bccd1dac3cdbee2' }"
}
