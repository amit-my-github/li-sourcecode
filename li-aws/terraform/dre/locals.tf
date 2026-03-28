locals {
  #
  # LOADBALANCERS
  alb                = module.alb
  alb_listener_https = module.alb_listener_https
  alb_int_name       = "alb-int"
  #
  # DATABASES
  owncloud = {
    db_subnets = var.env.subnets.dmz
  }
  wordpress = {
    db_subnets = var.env.subnets.cre
  }
  pingfederate = {
    db_subnets = var.env.subnets.cre
  }
}
