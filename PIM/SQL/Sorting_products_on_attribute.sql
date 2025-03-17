-- *** How the function works ***
-- Each parameter is explained below.
-- Filters products by category if categoryTerm is provided.
-- Filters products by name if searchTerm is provided.
-- Sorts results by name, price, or date added.

-- *** Examples of the function ***
-- Retrieve all products sorted by name : SELECT * FROM FindProductsBySorting();
-- Retrieve all products in the category "Gaming": SELECT * FROM FindProductsBySorting('Gaming');
-- Retrieve alle products including "laptop" in their name: SELECT * FROM FindProductsBySorting(NULL, 'Laptop');
-- Retrieve all products in the category "gaming" and sort it by price: SELECT * FROM FindProductsBySorting('Gaming', NULL, 'retail_price', 'ASC');
CREATE OR REPLACE FUNCTION FindProductsBySorting(
    categoryTerm VARCHAR(50) DEFAULT NULL, -- category
    searchTerm VARCHAR(50) DEFAULT NULL, -- name
    sortBy VARCHAR(50) DEFAULT 'name', -- attribute to sort by
    sortOrder VARCHAR(4) DEFAULT 'ASC' -- ASC = low to high : DESC = high to low
)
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
           products.depth, products.weight, products.color, products.long_descr,
           products.short_descr, products.date_added
    FROM products
    LEFT JOIN types ON products.sku = types.product
    LEFT JOIN categories ON types.category = categories.id
    WHERE (categoryTerm IS NULL OR categories.category = categoryTerm)
    AND (searchTerm IS NULL OR products.name LIKE '%' || searchTerm || '%')
    ORDER BY
        CASE WHEN sortBy = 'name' THEN products.name END ASC,
        CASE WHEN sortBy = 'retail_price' THEN products.retail_price END ASC,
        CASE WHEN sortBy = 'date_added' THEN products.date_added END ASC;
END;
$$ LANGUAGE plpgsql;


