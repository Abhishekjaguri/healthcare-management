USE [HealthCareDb_Abhishek_Jaguri]
GO
/****** Object:  Table [dbo].[Patient_Abhishek_Jaguri]    Script Date: 15-12-2026 16:17:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Patient_Abhishek_Jaguri](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PatientCode] [nvarchar](20) NOT NULL,
	[FirstName] [nvarchar](200) NOT NULL,
	[LastName] [nvarchar](200) NOT NULL,
	[DateOfBirth] [date] NOT NULL,
	[Gender] [nvarchar](20) NOT NULL,
	[Phone] [nvarchar](20) NOT NULL,
	[Email] [nvarchar](200) NULL,
	[AddressLine] [nvarchar](200) NOT NULL,
	[City] [nvarchar](200) NOT NULL,
	[State] [nvarchar](200) NOT NULL,
	[PostalCode] [nvarchar](200) NOT NULL,
	[EmergencyContactName] [nvarchar](200) NULL,
	[EmergencyContactPhone] [nvarchar](200) NULL,
	[Source] [nvarchar](20) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
 CONSTRAINT [PK_Patient_Abhishek_Jaguri] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PreAuthorization_Abhishek_Jaguri]    Script Date: 15-12-2026 16:17:25 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PreAuthorization_Abhishek_Jaguri](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ReferenceNumber] [nvarchar](20) NOT NULL,
	[PatientId] [int] NOT NULL,
	[InsuranceProvider] [nvarchar](200) NOT NULL,
	[PolicyNumber] [nvarchar](200) NOT NULL,
	[DiagnosisCode] [nvarchar](200) NOT NULL,
	[ProcedureCode] [nvarchar](200) NOT NULL,
	[ProcedureDescription] [nvarchar](200) NOT NULL,
	[RequestingDoctor] [nvarchar](200) NOT NULL,
	[PlannedDate] [date] NOT NULL,
	[EstimatedCost] [decimal](18, 2) NOT NULL,
	[Notes] [nvarchar](1000) NULL,
	[Status] [nvarchar](20) NOT NULL,
	[SubmittedAt] [datetime2](7) NULL,
	[DecidedAt] [datetime2](7) NULL,
	[DecisionRemarks] [nvarchar](500) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
 CONSTRAINT [PK_PreAuthorization_Abhishek_Jaguri] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[User_Abhishek_Jaguri]    Script Date: 15-12-2026 16:17:25 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[User_Abhishek_Jaguri](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [nvarchar](200) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[PasswordHash] [nvarchar](200) NOT NULL,
	[Role] [nvarchar](20) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
 CONSTRAINT [PK_User_Abhishek_Jaguri] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[PreAuthorization_Abhishek_Jaguri]  WITH CHECK ADD  CONSTRAINT [FK_PreAuthorization_Abhishek_Jaguri_Patient_Abhishek_Jaguri_PatientId] FOREIGN KEY([PatientId])
REFERENCES [dbo].[Patient_Abhishek_Jaguri] ([Id])
GO
ALTER TABLE [dbo].[PreAuthorization_Abhishek_Jaguri] CHECK CONSTRAINT [FK_PreAuthorization_Abhishek_Jaguri_Patient_Abhishek_Jaguri_PatientId]
GO
