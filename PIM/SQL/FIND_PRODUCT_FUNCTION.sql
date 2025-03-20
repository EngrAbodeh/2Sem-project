-- --
-- Below is an example of how to use this function.
-- SELECT * FROM FindProducts(filterTerm =>'Laptop', searchTerm => 'Pro')
-- You may add any extra clauses eg. WHERE and JOINS, since the result 
-- of this function, functions as a normal table.
-- By default (as of 15/03/24, commit 78bf915a2066b5c7fada961c556068280f07669b), 
-- it returns all attributes associated with a product.
-- --
CREATE OR REPLACE FUNCTION FindProducts(filterTerm VARCHAR(50) DEFAULT null, 
										   searchTerm VARCHAR(50) DEFAULT null)
RETURNS TABLE (
    sku INT,
    name VARCHAR,
    sales_price_vat DECIMAL,
    height INT,
    width INT,
    depth INT,
    weight DECIMAL,
    color VARCHAR,
    short_descr TEXT,
) 
AS $$
	BEGIN
	RETURN QUERY
		SELECT products.sku, products.name, products.sales_price_vat, products.height, products.width,
				products.depth, products.weight, products.color,products.short_descr
		FROM products
		LEFT JOIN types ON products.sku = types.product
		LEFT JOIN categories ON types.category = categories.id
		WHERE (filterTerm IS NULL OR categories.category = filterTerm)
		AND (searchTerm IS NULL OR products.name LIKE '%' || searchTerm || '%');
	END;
$$ LANGUAGE plpgsql;