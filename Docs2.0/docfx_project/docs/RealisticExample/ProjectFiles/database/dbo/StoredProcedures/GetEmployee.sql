CREATE PROCEDURE [dbo].[GetEmployee]
	@Guid UNIQUEIDENTIFIER = NULL,
	@FirstName NVARCHAR(50) = NULL,
	@MiddleName NVARCHAR(50) = NULL,
	@LastName NVARCHAR(50) = NULL,
	@Email NVARCHAR(256) = NULL
AS

	SELECT
	[E].[Guid],
	[E].[FirstName],
	[E].[MiddleName],
	[E].[LastName],
	[CI].[AddressLine1],
	[CI].[AddressLine2],
	[CI].[AddressCity],
	[CI].[AddressState],	
	[CI].[AddressZIP],	
	[CI].[HomePhone],
	[CI].[MobilePhone],
	[CI].[Email]
	FROM [dbo].[Employee] [E]
	INNER JOIN [dbo].[ContactInfo] [CI]
	ON [CI].EmployeeId = [E].Id
	WHERE [E].[Guid] = ISNULL(@Guid,[E].[Guid])
	AND 1 = CASE WHEN ISNULL(@FirstName,'') = '' OR [E].[FirstName] LIKE @FirstName + '%' THEN 1 ELSE 0 END	
	AND 1 = CASE WHEN ISNULL(@MiddleName,'') = '' OR [E].[MiddleName] LIKE @MiddleName + '%' THEN 1 ELSE 0 END
	AND 1 = CASE WHEN ISNULL(@LastName,'') = '' OR [E].[LastName] LIKE @LastName + '%' THEN 1 ELSE 0 END
	AND ISNULL([CI].[Email],'') = ISNULL(@Email,ISNULL([CI].[Email],''))
	

RETURN 1
GO