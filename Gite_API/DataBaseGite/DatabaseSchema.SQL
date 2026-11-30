CREATE TABLE Gebruiker(
    GebruikerID INT IDENTITY(1,1) PRIMARY KEY,
    GebruikersNaam VARCHAR NOT NULL UNIQUE,
    Email VARCHAR,
    WachtWoord VARCHAR
);
CREATE TABLE Eigenaar(
    GebruikerID INT PRIMARY KEY FOREIGN KEY REFERENCES Gebruiker(GebruikerID),
    GezagOver VARCHAR NOT NULL
);
CREATE TABLE Gast(
    GebruikerID INT PRIMARY KEY FOREIGN KEY REFERENCES Gebruiker(GebruikerID),
    Voornaam VARCHAR NOT NULL,
    Achternaam VARCHAR NOT NULL,
    Leeftijd INT NOT NULL,
    TelefoonNummer VARCHAR NOT NULL,
    Kenteken VARCHAR
);
CREATE TABLE WerkNemer(
    GebruikerID INT PRIMARY KEY FOREIGN KEY REFERENCES Gebruiker(GebruikerID),
    BaanBeschrijving VARCHAR,
    Actief BIT NOT NULL
);
CREATE TABLE Rekening(
    RekeningID INT IDENTITY(1,1) PRIMARY KEY,
    Balans FLOAT NOT NULL,
    TotaleKosten FLOAT NOT NULL
);
CREATE TABLE Reservering(
    ReserveringID INT IDENTITY(1,1) PRIMARY KEY,
    GastID INT FOREIGN KEY REFERENCES Gast(GebruikerID),
    RekeningID INT FOREIGN KEY REFERENCES Rekening(RekeningID),
    StartDatum DATE NOT NULL,
    EindDatum DATE NOT NULL
);
CREATE TABLE Accommodatie(
    AccommodatieID INT IDENTITY(1,1) PRIMARY KEY,
    Beschikbaar BIT NOT NULL,
    Reden VARCHAR,
    Naam VARCHAR NOT NULL,
    Beschrijving VARCHAR NOT NULL,
);
CREATE TABLE Gite(
    AccommodatieID INT PRIMARY KEY FOREIGN KEY REFERENCES Accommodatie(AccommodatieID),
    Adres VARCHAR NOT NULL,
    HoeveelheidSlaapPlekken INT NOT NULL
);
CREATE TABLE AccommodatienaarReservering(
    AccommodatieReserveringID INT IDENTITY(1,1) PRIMARY KEY,
    AccommodatieID INT FOREIGN KEY REFERENCES Accommodatie(AccommodatieID),
    ReserveringID INT FOREIGN KEY REFERENCES Reservering(ReserveringID)
);
CREATE TABLE Faciliteit(
    FaciliteitID INT IDENTITY(1,1) PRIMARY KEY,
    Naam VARCHAR NOT NULL,
    Beschrijving VARCHAR,
    CapaciteitPerEenheid INT NOT NULL,
    Eenheid VARCHAR NOT NULL
);
CREATE TABLE FaciliteitnaarReservering(
    FaciliteitnaarReservering INT IDENTITY(1,1) PRIMARY KEY,
    FaciliteitID INT FOREIGN KEY REFERENCES Faciliteit(FaciliteitID),
    ReserveringID INT FOREIGN KEY REFERENCES Reservering(ReserveringID),
    Hoeveelheid INT NOT NULL
);
CREATE TABLE Tarief(
    TariefID INT IDENTITY(1,1) PRIMARY KEY,
    Bechrijving VARCHAR NOT NULL,
    PrijsPerEenheid FLOAT NOT NULL,
    Eenheid VARCHAR NOT NULL
);
CREATE TABLE TariefnaarAccommodatie(
    TariefID INT PRIMARY KEY FOREIGN KEY REFERENCES Tarief(TariefID),
    AccommodatieID INT NOT NULL FOREIGN KEY REFERENCES Accommodatie(AccommodatieID),
    Beschrijving VARCHAR NOT NULL 
);
CREATE TABLE TariefnaarFaciliteit(
    TariefID INT PRIMARY KEY FOREIGN KEY REFERENCES Tarief(TariefID),
    FaciliteitID INT NOT NULL FOREIGN KEY REFERENCES Faciliteit(FaciliteitID),
    Beschrijving VARCHAR NOT NULL
);
CREATE TABLE Korting(
    KortingID INT IDENTITY(1,1) PRIMARY KEY,
    Naam INT,
    Beschrijving INT,
    FlatDiscount FLOAT,
    PercentileDiscount FLOAT,
);
CREATE TABLE KortingnaarRekening(
    KortingnaarRekeningID INT IDENTITY(1,1) PRIMARY KEY,
    KortingID INT NOT NULL FOREIGN KEY REFERENCES Korting(KortingID),
    RekeningID INT NOT NULL FOREIGN KEY REFERENCES Rekening(RekeningID)
);
CREATE TABLE Log(
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    GebruikerID INT FOREIGN KEY REFERENCES Gebruiker(GebruikerID),
    Datum DATE,
    QueryType VARCHAR
);
CREATE TABLE Belasting(
    BelastingID INT IDENTITY(1,1) PRIMARY KEY,
    Naam INT,
    Beschijving INT,
    FlatTax FLOAT,
    PercentileTax FLOAT
);
CREATE TABLE BelastingnaarRekening(
    BelastingnaarRekeningID INT IDENTITY(1,1) PRIMARY KEY,
    BelastingID INT NOT NULL FOREIGN KEY REFERENCES Belasting(BelastingID),
    RekeningID INT NOT NULL FOREIGN KEY REFERENCES Rekening(RekeningID)
);
CREATE TABLE Betaling(
    BetalingID INT IDENTITY(1,1) PRIMARY KEY,
    RekeningID INT FOREIGN KEY REFERENCES Rekening(RekeningID),
    Hoeveelheid FLOAT NOT NULL
);
