--Steps to test RLS functionality:

-- 1. Set the session context to match your screenshot
EXEC sp_set_session_context @key=N'TenantId', @value='8c36ea58-8d09-47e8-afff-4ca8a80f099c';

-- 2. Now the data will appear
SELECT * FROM Products;

-- 3. To prove RLS is working, clear it and try again
EXEC sp_set_session_context @key=N'TenantId', @value=NULL;
SELECT * FROM Products; -- This will return 0 rows again