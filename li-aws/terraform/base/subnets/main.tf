# Internet gateway for Public subnet
resource "aws_internet_gateway" "gw" {
  vpc_id = var.subnet.vpc_id

  tags = {
    Name = "igw_${var.subnet.environment.full}"
  }
}
# Subnet Public, a private subnet with internet access.
resource "aws_subnet" "sn_public_a" {
  vpc_id            = var.subnet.vpc_id
  cidr_block        = var.subnet.cidr_blocks_public.0
  availability_zone = var.subnet.availability_zones.0

  tags = {
    Name = "sn-public-a-${var.subnet.environment.single}"
  }
}
resource "aws_subnet" "sn_public_b" {
  vpc_id            = var.subnet.vpc_id
  cidr_block        = var.subnet.cidr_blocks_public.1
  availability_zone = var.subnet.availability_zones.1

  tags = {
    Name = "sn-public-b-${var.subnet.environment.single}"
  }
}
resource "aws_route_table" "rt_public" {
  vpc_id = var.subnet.vpc_id

  tags = {
    Name = "rt_public_${var.subnet.environment.single}"
  }
}
resource "aws_route" "public" {
  destination_cidr_block = "0.0.0.0/0"
  gateway_id             = aws_internet_gateway.gw.id
  route_table_id         = aws_route_table.rt_public.id
}
resource "aws_route_table_association" "rt_public_a" {
  subnet_id      = aws_subnet.sn_public_a.id
  route_table_id = aws_route_table.rt_public.id
}
resource "aws_route_table_association" "rt_public_b" {
  subnet_id      = aws_subnet.sn_public_b.id
  route_table_id = aws_route_table.rt_public.id
}

# Private Subnet

resource "aws_subnet" "sn_private_a" {
  vpc_id            = var.subnet.vpc_id
  cidr_block        = var.subnet.cidr_blocks_private.0
  availability_zone = var.subnet.availability_zones.0

  tags = {
    Name = "sn-private-a-${var.subnet.environment.single}"
  }
}

resource "aws_subnet" "sn_private_b" {
  vpc_id            = var.subnet.vpc_id
  cidr_block        = var.subnet.cidr_blocks_private.1
  availability_zone = var.subnet.availability_zones.1

  tags = {
    Name = "sn-private-b-${var.subnet.environment.single}"
  }
}

resource "aws_route_table" "rt_private" {
  vpc_id = var.subnet.vpc_id

  tags = {
    Name = "rt_private_${var.subnet.environment.single}"
  }
}

resource "aws_route_table_association" "rt_private_a" {
  subnet_id      = aws_subnet.sn_private_a.id
  route_table_id = aws_route_table.rt_private.id
}

resource "aws_route_table_association" "rt_private_b" {
  subnet_id      = aws_subnet.sn_private_b.id
  route_table_id = aws_route_table.rt_private.id
}

resource "aws_eip" "eip" {
  vpc        = true
  depends_on = [aws_internet_gateway.gw]

  tags = {
    Name        = "elastic-ip-${var.subnet.environment.single}"
    Environment = var.subnet.environment.full
  }
}

resource "aws_nat_gateway" "nat" {
  allocation_id = aws_eip.eip.id
  subnet_id     = aws_subnet.sn_public_a.id
  depends_on    = [aws_internet_gateway.gw]

  tags = {
    Name = "nat-gateway-${var.subnet.environment.single}"
  }
}

resource "aws_route" "nat_private_to_public" {
  destination_cidr_block = "0.0.0.0/0"
  nat_gateway_id         = aws_nat_gateway.nat.id
  route_table_id         = aws_route_table.rt_private.id
}
