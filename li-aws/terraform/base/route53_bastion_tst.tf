# BASTION RECORDS
# PRIVATE
module "route53_record_bastion_private" {
  source = "../../modules/route53/record"

  record = {
    zone_id = var.env.zone_ids.private
    name    = "bastion.${var.env.domains.private}"
    type    = "A"
    ttl     = "300"
    records = [module.bastion.private_ip]
  }
}
# PUBLIC
module "route53_record_bastion_public" {
  source = "../../modules/route53/record"

  record = {
    zone_id = var.env.zone_ids.public
    name    = "bastion.${var.env.domains.public}"
    type    = "A"
    ttl     = "300"
    records = [aws_eip.bastion_eip.public_ip]
  }
}
