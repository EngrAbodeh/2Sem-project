-- How to use:
-- If your (local) database doesn't already have this function, skip step 1.
-- Execute the step 2 query.

-- Below is an example of how to use this function.
-- SELECT * FROM FilterProducts('Monitor');
-- You may add any extra clauses eg. WHERE and JOINS, since the result 
-- of this function, functions as a normal table.
-- By default (as of 15/03/24, commit 78bf915a2066b5c7fada961c556068280f07669b), 
-- it returns all attributes associated with a normal product.
-- The before mentioned is subject to change, since plans of merging this function, with a
-- sorting/searching function, have been made.

-- # Step 1
DROP FUNCTION FilterProducts(filterTerm VARCHAR(50));

-- # Step 2
CREATE OR REPLACE FUNCTION FilterProducts(filterTerm VARCHAR(50))
RETURNS TABLE (
    sku INT,
    name VARCHAR,
    manufacturer VARCHAR,
    retail_price DECIMAL,
    sales_price_vat DECIMAL,
    sales_price DECIMAL,
    height INT,
    width INT,
    depth INT,
    weight DECIMAL,
    color VARCHAR,
    long_descr TEXT,
    short_descr TEXT,
    date_added TIMESTAMP
) 
AS $$
	BEGIN
	RETURN QUERY
		SELECT products.sku, products.name, products.manufacturer, products.retail_price,
				products.sales_price_vat, products.sales_price, products.height, products.width,
				products.depth, products.weight, products.color, products.long_descr, products.short_descr, 
				products.date_added
		FROM products
		LEFT JOIN types ON products.sku = types.product
		LEFT JOIN categories ON types.category = categories.id
		WHERE categories.category = filterTerm;
	END;
$$ LANGUAGE plpgsql;