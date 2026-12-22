/*
    Run this script in both ESH databases:
        172.16.3.10 / gemmasoftTest
        172.16.3.10 / gemmasoft

    The values are the active Design Family Name masters currently available
    in GMK Test and GMK Production. The script is idempotent.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @lookup_id bigint;

SELECT @lookup_id = lookup_id
FROM dbo.lookup_type
WHERE RTRIM(lookup_type) = 'FAMILY-NAME-GMK';

IF @lookup_id IS NULL
    THROW 51000, 'ESH lookup type FAMILY-NAME-GMK is not installed.', 1;

UPDATE dbo.lookup_values
SET lookup_value = N'BAND',
    lookup_value_short_code = 'BAND',
    active = 1
WHERE lookup_id = @lookup_id
  AND RTRIM(lookup_value_code) = 'BAND'
  AND RTRIM(lookup_value) = 'Band';

DECLARE @gmk_values TABLE
(
    lookup_value_code nchar(40) NOT NULL,
    lookup_value nchar(100) NOT NULL,
    lookup_value_short_code char(20) NOT NULL
);

INSERT INTO @gmk_values
    (lookup_value_code, lookup_value, lookup_value_short_code)
VALUES
        (N'SUPERSOFT', N'SUPER SOFT', N'SUPERSOFT'),
        (N'CLEANCUT', N'CLEAN CUT', N'CLEANCUT'),
        (N'MELANGE', N'MELANGE', N'MELANGE'),
        (N'PERFORATED', N'PERFORATED', N'PERFORATED'),
        (N'COMPRESSION', N'COMPRESSION', N'COMPRESSION'),
        (N'SHAPEWEAR', N'SHAPEWEAR', N'SHAPEWEAR'),
        (N'JELLY', N'JELLY', N'JELLY'),
        (N'FASHION', N'FASHION', N'FASHION'),
        (N'SPACER PREM', N'SPACER PREMIUM', N'SPACER PREM'),
        (N'SPACER', N'SPACER', N'SPACER'),
        (N'THIN SPACER', N'THIN SPACER', N'THIN SPACER'),
        (N'JACQUARD', N'JACQUARD', N'JACQUARD'),
        (N'PIQUE', N'PIQUE', N'PIQUE'),
        (N'MESHPANEL', N'MESH PANELS', N'MESHPANEL'),
        (N'SPORTSCASUAL', N'SPORTS CASUAL', N'SPORTSCASUAL'),
        (N'RIB', N'RIB', N'RIB'),
        (N'50_GAUGE', N'50 GAUGE', N'50_GAUGE'),
        (N'STRIPES', N'STRIPES', N'STRIPES'),
        (N'MODAL', N'MODAL', N'MODAL'),
        (N'MOTIONFLOW', N'MOTION FLOW', N'MOTIONFLOW'),
        (N'BASIC', N'BASIC', N'BASIC'),
        (N'MULTIWAY', N'MULTIWAY', N'MULTIWAY'),
        (N'BLENDS', N'BLENDS', N'BLENDS'),
        (N'TOTALSUPPORT', N'TOTAL SUPPORT', N'TOTALSUPPORT'),
        (N'ULTRAKNITS', N'ULTRA KNITS', N'ULTRAKNITS'),
        (N'WINGS', N'WINGS', N'WINGS'),
        (N'METALLIC', N'METALLIC', N'METALLIC'),
        (N'BAND', N'BAND', N'BAND'),
        (N'RIBCUT', N'RIB CUT', N'RIBCUT'),
        (N'2D', N'2D', N'2D'),
        (N'UNKNOWN', N'UNKNOWN', N'UNKNOWN'),
        (N'SHIRT', N'SHIRT', N'SHIRT'),
        (N'GRIP', N'GRIP', N'GRIP'),
        (N'MODALMIX', N'MODAL MIX', N'MODALMIX'),
        (N'LEGGINGS', N'LEGGINGS', N'LEGGINGS'),
        (N'ECO', N'ECO', N'ECO'),
        (N'SPACERJACQ', N'SPACERJACQ', N'SPACERJACQ'),
        (N'FASHIONJACQ', N'FASHION JACQUARD', N'FASHIONJACQ'),
        (N'COTTON LACE', N'COTTON LACE', N'COTTON LACE'),
        (N'NATURE LOOK', N'NATURE LOOK', N'NATURE LOOK'),
        (N'SPORT JACQUARDS', N'SPORT JACQUARD', N'SPORT JACQUARDS'),
        (N'44 GAUGE', N'44 GAUGE', N'44 GAUGE'),
        (N'BODY  MAPPING', N'BODY  MAPPING', N'BODY  MAPPING'),
        (N'ULTRA KNITS', N'ULTRA KNITS', N'ULTRA KNITS'),
        (N'D2D', N'D2D', N'D2D'),
        (N'SPACER THROUGH', N'SPACER THROUGH', N'SPACER THROUGH'),
        (N'SPORTS BRA', N'SPORTS BRA', N'SPORTS BRA'),
        (N'SPACER JACQUARD', N'SPACER JACQUARD', N'SPACER JACQUARD'),
        (N'3D', N'3D', N'3D'),
        (N'INTERFILIERE', N'INTERFILIERE', N'INTERFILIERE'),
        (N'YOGA', N'YOGA', N'YOGA'),
        (N'DENIM', N'DENIM', N'DENIM'),
        (N'GREEN', N'GREEN', N'GREEN'),
        (N'WELLNESS', N'WELLNESS', N'WELLNESS'),
        (N'MICRO FIBER', N'MICRO FIBER', N'MICRO FIBER'),
        (N'MEDICAL', N'MEDICAL', N'MEDICAL'),
        (N'SOFT TERRY', N'SOFT TERRY', N'SOFT TERRY'),
        (N'PLUSH SPACER', N'PLUSH SPACER', N'PLUSH SPACER'),
        (N'4D', N'4D', N'4D'),
        (N'POINTELLE', N'POINTELLE', N'POINTELLE'),
        (N'LONG LASTING', N'COOL COMFORT', N'LONG LASTING'),
        (N'BIJOU', N'BIJOU', N'BIJOU'),
        (N'ELASTREME', N'ELASTREME', N'ELASTREME'),
        (N'METALLIC & SHINE', N'METALLIC & SHINE', N'METALLIC & SHINE'),
        (N'PLUSH COTTON', N'PLUSH COTTON', N'PLUSH COTTON'),
        (N'LUXE SPACE', N'LUXE SPACE', N'LUXE SPACE'),
        (N'FIT CUT', N'FIT CUT', N'FIT CUT'),
        (N'LOOSE', N'LOOSE', N'LOOSE'),
        (N'SIMPLEX', N'SIMPLEX', N'SIMPLEX'),
        (N'COMFY', N'COMFY', N'COMFY'),
        (N'LOUNGE', N'LOUNGE', N'LOUNGE'),
        (N'PREMIUM COTTON', N'PREMIUM COTTON', N'PREMIUM COTTON'),
        (N'SWIM', N'SWIM', N'SWIM'),
        (N'LOUNGE,ABOUT BAMBOO', N'LOUNGE,ABOUT BAMBOO', N'LOUNGE,ABOUT BAMBOO'),
        (N'ABOUT BAMBOO', N'ABOUT BAMBOO', N'ABOUT BAMBOO'),
        (N'ABOUT WOOL', N'ABOUT WOOL', N'ABOUT WOOL'),
        (N'ONE TO TWO', N'ONE TO TWO', N'ONE TO TWO'),
        (N'TWO TO THREE', N'TWO TO THREE', N'TWO TO THREE'),
        (N'WAFFLE', N'WAFFLE', N'WAFFLE'),
        (N'MEN''S INNER', N'MEN''S INNER', N'MEN''S INNER'),
        (N'ULTRA LIGHT', N'ULTRA LIGHT', N'ULTRA LIGHT'),
        (N'OUTERWEAR', N'OUTERWEAR', N'OUTERWEAR'),
        (N'CASHMERE', N'CASHMERE', N'CASHMERE'),
        (N'PREMIUM', N'PREMIUM', N'PREMIUM'),
        (N' SOCCER', N' SOCCER', N' SOCCER'),
        (N'5 Layer', N'5 Layer', N'5 Layer'),
        (N'FREE CUT', N'FREE CUT', N'FREE CUT'),
        (N'ULTRAWEAR', N'ULTRAWEAR', N'ULTRAWEAR'),
        (N'WEAVE TEX', N'WEAVE TEX', N'WEAVE TEX'),
        (N'WEAVE TECH', N'WEAVE TECH', N'WEAVE TECH'),
        (N'PREMIUM FSC', N'PREMIUM FSC', N'PREMIUM FSC'),
        (N'FINE WEAVE', N'FINE WEAVE', N'FINE WEAVE'),
        (N'LINING', N'LINING', N'LINING'),
        (N'WARM', N'WARM', N'WARM'),
        (N'SOFT SPRING', N'SOFT SPRING', N'SOFT SPRING'),
        (N'3 PLATES', N'3 PLATES', N'3 PLATES'),
        (N'BRA&PANTY', N'Bra&panty', N'BRA&PANTY'),
        (N'Cotton Mesh', N'Cotton Mesh', N'Cotton Mesh'),
        (N'2 PLATES', N'2 PLATES', N'2 PLATES'),
        (N'SECOND SKIN', N'SECOND SKIN', N'SECOND SKIN');

INSERT INTO dbo.lookup_values
    (lookup_id, lookup_value_code, lookup_value, lookup_value_short_code,
     parent_lookup_value_id, active, SortOrder)
SELECT @lookup_id,
       source_value.lookup_value_code,
       source_value.lookup_value,
       LEFT(source_value.lookup_value_short_code, 20),
       NULL,
       1,
       0
FROM @gmk_values source_value
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.lookup_values existing_value
    WHERE existing_value.lookup_id = @lookup_id
      AND RTRIM(existing_value.lookup_value_code) = RTRIM(source_value.lookup_value_code)
      AND RTRIM(existing_value.lookup_value) = RTRIM(source_value.lookup_value)
);

COMMIT TRANSACTION;
GO
