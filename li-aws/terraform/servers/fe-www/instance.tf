resource "aws_instance" "fe_www" {

  count = var.instance.count

  ami                    = var.instance.fe_www.ami
  iam_instance_profile   = "LI-FE-WWW-${upper(var.instance.env.names.short)}"
  instance_type          = var.instance.fe_www.instance_type
  key_name               = "bastion-${var.instance.env.names.single}"
  subnet_id              = var.instance.env.subnets.dmz[count.index]
  vpc_security_group_ids = var.instance.vpc_security_group_ids

  root_block_device {
    delete_on_termination = true
    volume_size           = 50
    encrypted             = true
    tags                  = var.instance.env.tmp_tag_fix
  }

  tags = {
    aws_env                = var.instance.env.names.short
    build_env              = var.instance.env.names.single
    ec2_service_monitoring = "IIS"
    Environment            = var.instance.env.names.full
    fe                     = "www"
    fe_www                 = var.instance.env.names.single
    fe_www_deploy_zone     = replace(var.instance.env.availability_zones[count.index], "-", "_")
    li                     = "fe"
    li_fe                  = var.instance.env.names.single
    li_hostname            = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}"
    map-migrated           = var.instance.fe_www.map_migrated[count.index]
    Name                   = "${var.instance.fe_www.hostname}${count.index + 1}"
    OS                     = "windows"
  }

}
resource "null_resource" "fe_www" {
  count = var.instance.count

  depends_on = [
    aws_ebs_volume.windows_data
  ]

  triggers = {
    cluster_instance_ids = join(",", aws_instance.fe_www.*.id)
  }

  provisioner "local-exec" {
    command = "ansible-playbook ../../ansible/configure_fe.yml --limit=tag_Name_${var.instance.hostname}${count.index + 1}"
    # for debug set on_failure
    on_failure = continue
  }

}

# INTERNAL DOMAIN (LB)
resource "aws_route53_record" "fe_www" {
  count = var.instance.count

  zone_id = var.instance.dns_zones.private
  name    = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}.${var.instance.env.domains.private}"
  type    = "A"
  ttl     = "300"
  records = [aws_instance.fe_www[count.index].private_ip]
}
