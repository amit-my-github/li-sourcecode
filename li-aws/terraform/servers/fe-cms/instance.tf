# FE_CMS
# INSTANCE
resource "aws_instance" "fe_cms" {

  count                  = var.instance.count
  ami                    = var.instance.fe_cms.ami
  instance_type          = var.instance.fe_cms.instance_type
  subnet_id              = var.instance.env.subnets.dmz[count.index]
  key_name               = "bastion-${var.instance.env.names.single}"
  iam_instance_profile   = "LI-FE-CMS-${upper(var.instance.env.names.short)}"
  vpc_security_group_ids = var.instance.vpc_security_group_ids

  root_block_device {
    delete_on_termination = var.instance.fe_cms.delete_on_termination
    # encrypted             = true
    tags        = var.instance.env.tmp_tag_fix
    volume_type = "gp3"
  }

  tags = {
    aws_env                = var.instance.env.names.short
    build_env              = var.instance.env.names.single
    Environment            = var.instance.env.names.full
    fe                     = "cms"
    fe_cms                 = var.instance.env.names.single
    li                     = "fe"
    li_fe                  = var.instance.env.names.single
    li_hostname            = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}"
    map-migrated           = var.instance.fe_cms.map_migrated[count.index]
    Name                   = upper("${var.instance.hostname}${count.index + 1}")
    OS                     = "linux"
    ec2_service_monitoring = "NS_PFS"
  }

}

resource "null_resource" "fe_cms" {
  count = var.instance.count

  depends_on = [
    aws_ebs_volume.data
  ]

  triggers = {
    cluster_instance_id = aws_instance.fe_cms[count.index].id
  }

  provisioner "local-exec" {
    command    = "ansible-playbook ../../ansible/configure_fe_cms.yml ../../ansible/deploy_fe_cms.yml --limit=tag_Name_${var.instance.hostname}${count.index + 1}"
    on_failure = continue
  }

}

# INTERNAL DOMAIN (LB)
resource "aws_route53_record" "fe_cms" {
  count = var.instance.count

  zone_id = var.instance.dns_zones.private
  name    = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}.${var.instance.env.domains.private}"
  type    = "A"
  ttl     = "300"
  records = [aws_instance.fe_cms[count.index].private_ip]

}

