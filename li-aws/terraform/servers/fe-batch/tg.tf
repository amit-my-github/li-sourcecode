# API
module "tg_fe_batch_api_9100" {
  source = "../../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.instance.env.vpc_id
    name                 = "TG-FE-BATCH-API-9100"
    port                 = 9100
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 9100
    health_check_path     = "/api/Health/Status/GetStatus"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}

resource "aws_lb_target_group_attachment" "lb_tg_attachment_api_9100" {
  count            = var.instance.count
  target_group_arn = module.tg_fe_batch_api_9100.target_group_arn
  target_id        = element(split(",", join(",", aws_instance.fe_batch.*.id)), count.index)
  port             = 9100
}
# FE SERVICES
module "lb_fe_batch_services_9901" {
  source = "../../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.instance.env.vpc_id
    name                 = "TG-FE-BATCH-SERVICES-9901"
    port                 = 9901
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 9901
    health_check_path     = "/LIServices/Health/GetStatus"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}

resource "aws_lb_target_group_attachment" "lb_tg_attachment_services_9901" {
  count = var.instance.count

  target_group_arn = module.lb_fe_batch_services_9901.target_group_arn
  target_id        = element(split(",", join(",", aws_instance.fe_batch.*.id)), count.index)
  port             = 9901
}
# NETWORK LOADBALANCER
# FE SERVICES
module "nlb_services_9900" {
  source = "../../modules/lb/network/target_group"

  target_group = {
    vpc_id               = var.instance.env.vpc_id
    name                 = "TG-FE-BATCH-SERVICES-TCP-9900"
    port                 = 9900
    protocol             = "TCP"
    deregistration_delay = "10"
  }

}

resource "aws_lb_target_group_attachment" "nlb_tg_attachment_services_9900" {
  count = var.instance.count

  target_group_arn = module.nlb_services_9900.target_group_arn
  target_id        = element(split(",", join(",", aws_instance.fe_batch.*.id)), count.index)
  port             = 9900
}

# API PER SERVER
module "tg_fe_batch_api_9100_server" {
  count = var.instance.count

  source = "../../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.instance.env.vpc_id
    name                 = upper("TG-FE-BATCH-API-9100-${var.instance.env.names.single}0${count.index + 1}")
    port                 = 9100
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 9100
    health_check_path     = "/api/Health/Status/GetStatus"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}

resource "aws_lb_target_group_attachment" "lb_tg_attachment_api_9100_server" {
  count            = var.instance.count
  target_group_arn = module.tg_fe_batch_api_9100_server[count.index].target_group_arn
  target_id        = element(split(",", join(",", aws_instance.fe_batch.*.id)), count.index)
  port             = 9100
}


# module "nlb_services_9900_server" {
#   count = var.instance.count

#   source = "../../modules/lb/network/target_group"
#   target_group = {
#     vpc_id               = var.instance.env.vpc_id
#     name                 = upper("TG-FE-BATCH-SERVICES-TCP-9900-${var.instance.env.names.single}0${count.index + 1}")
#     port                 = 9900
#     protocol             = "TCP"
#     deregistration_delay = "10"
#   }

# }

# resource "aws_lb_target_group_attachment" "nlb_tg_attachment_services_9900_server" {
#   count = var.instance.count

#   target_group_arn = module.nlb_services_9900_server[count.index].target_group_arn
#   target_id        = element(split(",", join(",", aws_instance.fe_batch.*.id)), count.index)
#   port             = 9900
# }


module "lb_fe_batch_services_9901_server" {
  count = var.instance.count

  source = "../../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.instance.env.vpc_id
    name                 = upper("TG-FE-BATCH-SERVICES-9901-${var.instance.env.names.single}0${count.index + 1}")
    port                 = 9901
    protocol             = "HTTP"
    deregistration_delay = "10"

    health_check_port     = 9901
    health_check_path     = "/LIServices/Health/GetStatus"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }
  }
}

resource "aws_lb_target_group_attachment" "lb_tg_attachment_services_9901_server" {
  count = var.instance.count

  target_group_arn = module.lb_fe_batch_services_9901_server[count.index].target_group_arn
  target_id        = element(split(",", join(",", aws_instance.fe_batch.*.id)), count.index)
  port             = 9901
}
