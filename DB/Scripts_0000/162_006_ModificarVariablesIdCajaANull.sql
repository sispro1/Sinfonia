use pv_sinfonia
  UPDATE variable_config 
	SET
		id_caja = null	
		where	nombre = 'PIX_ANCHO_IMG_PROMO' or 
				nombre = 'PIX_ALTO_IMG_PROMO' or
				nombre = 'URL_PROMO_DEFAULT'  	