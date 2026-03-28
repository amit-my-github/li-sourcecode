# EXTERNAL LOADBALANCER
module "alb" {
  source = "../modules/lb/application"

  alb = {

    name               = "alb-${var.env.names.short}"
    internal           = false
    load_balancer_type = "application"
    security_groups    = [module.sg_alb.id]
    subnets            = var.env.subnets.edg
    idle_timeout       = 300
    enable_http2       = var.env.alb.enable_http2

  }
}
