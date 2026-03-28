locals {
  #
  # LOADBALANCERS
  alb                = module.alb
  alb_listener_https = module.alb_listener_https
  alb_int_name       = "alb-int-tst"
  #
  # DATABASES
  owncloud = {
    db_subnets = var.env.subnets.cre
  }
  wordpress = {
    db_subnets = var.env.subnets.cre
  }
  pingfederate = {
    db_subnets = var.env.subnets.cre
  }
}
