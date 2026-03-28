# INTERNAL LOADBALANCER
module "alb_int" {
  source = "../modules/lb/application"

  alb = {
    name               = local.alb_int_name
    security_groups    = [module.sg_alb_int.id, module.sg_solr.id, module.sg_backend.id, module.sg_fe_app.id, module.sg_fe_www.id]
    internal           = true
    subnets            = var.env.subnets.dmz
    load_balancer_type = "network"
    idle_timeout       = 300
    enable_http2       = var.env.alb_int.enable_http2
  }
}
