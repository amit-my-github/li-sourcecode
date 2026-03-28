# NETWORK LOADBALANCER
module "nlb" {
  source = "../modules/lb/network"

  nlb = {
    name     = "nlb-int"
    internal = true
    subnets  = var.env.subnets.dmz
  }
}
