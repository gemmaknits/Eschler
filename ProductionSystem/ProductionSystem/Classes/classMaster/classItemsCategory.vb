Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections.Generic
Public Class classItemsCategory

    Public Structure ItemsCategory_Header
        '-=============== Items Category =============================
        Dim items_category_id As Int32
        Dim items_category_set_id As Nullable(Of Int32)
        Dim itcd As String
        Dim itcatcd As String
        Dim itsubcatcd As String
        Dim itgroupcd As String
        Dim itsubcd As String
        Dim items_sub_group2_id As Nullable(Of Int32)    'Insert By Sitthana 20171219
        Dim ittypecd As String
        Dim itsubcd2 As String
        Dim creation_date As Nullable(Of DateTime)
        Dim created_by As String
        Dim last_modified_date As Nullable(Of DateTime)
        Dim last_modified_by As String
        Dim category_enabled As String
        Dim itnaturecd As String
        Dim msgerr As String

        '-============================================================
    End Structure

    Public Structure ItemsProperties_Header
        '-============== Items Properties=============================
        Dim items_properties_id As Int64
        Dim itcd As String
        Dim lookup_id As Nullable(Of Int64)
        Dim lookup_value_id As Nullable(Of Int64)
        '-============================================================
    End Structure
    Public Class ItemsCategorySyncResult
        Public Success As Boolean = False
        Public Message As String = ""
        Public CategoriesInserted As Integer = 0
        Public CategoriesUpdated As Integer = 0
        Public PropertiesInserted As Integer = 0
        Public PropertiesUpdated As Integer = 0
        Public Warnings As New List(Of String)
    End Class

    Private Const GmkServer As String = "172.16.3.4"
    Private Const GmkUserId As String = "sa"
    Private Const GmkPassword As String = "sql@min"
    Private Const LegacyFamilyLookupType As String = "FAMILY-NAME"
    Private Const GmkFamilyLookupType As String = "FAMILY-NAME-GMK"
    Private Const GmkFamilyLookupName As String = "DESIGN FAMILY NAME GMK"
    Private Const DestinationFamilyLookupType As String = "FAMILY-NAME"

    ''' <summary>
    ''' Sends the saved ESH Inventory Category and Properties for one design to GMK.
    ''' Destination IDs are resolved from destination master data; ESH IDs are never copied.
    ''' GMK-only rows are intentionally left untouched.
    ''' </summary>
    Public Function SendItemsCategoryToGMK(ByVal itemCode As String, ByVal itemNature As String, _
                                           ByVal sourceCategories As DataTable, ByVal sourceProperties As DataTable, _
                                           ByVal userId As String) As ItemsCategorySyncResult
        Dim result As New ItemsCategorySyncResult()
        Try
            If String.IsNullOrWhiteSpace(itemCode) Then Throw New Exception("Design No. is empty")
            If sourceCategories Is Nothing OrElse sourceCategories.Rows.Count = 0 Then Throw New Exception("ESH has no Inventory Category rows")

            Dim sourceSets As DataTable = GetItemsCategorySet(0, userId)
            Dim sourceSubGroups As DataTable = getComboItemsSubGroup2(itemNature, 0)
            Dim sourceCategoriesMaster As DataTable = GetItemsCat("", itemNature, 0, userId)
            Dim sourceSubCategoriesMaster As DataTable = GetItemsSubCat("", itemNature, 0, userId)
            Dim sourceGroupsMaster As DataTable = GetItemsGroup("", itemNature, 0, userId)
            Dim sourceSubsMaster As DataTable = GetItemsSub("", itemNature, 0, userId)
            Dim sourceTypesMaster As DataTable = GetItemsType("", itemNature, 0, userId)
            Dim sourceSubs2Master As DataTable = GetItemsSub2("", itemNature, 0, userId)
            Dim sourceLookupTypes As DataTable = GetLookUpType(0, userId)
            Dim sourceLookupValues As DataTable = GetLookUpValues(0, userId)

            Using conn As New SqlConnection(GmkConnectionString())
                conn.Open()
                Using tran As SqlTransaction = conn.BeginTransaction()
                    Try
                        If Not GmkDesignExists(conn, tran, itemCode) Then
                            Throw New Exception("Design No. " & itemCode & " ไม่พบใน GMK กรุณาส่ง Design Master ไป GMK ก่อน")
                        End If

                        Dim destinationSets As DataTable = GetGmkTable(conn, tran, "p_inventory_category_select_items_category_set", _
                                                                       New String() {"@items_category_set_id", "@logempcd"}, _
                                                                       New Object() {0, userId})
                        Dim destinationCategoriesMaster As DataTable = GetGmkTable(conn, tran, "p_inventory_category_Combo_items_cat", _
                                                                                   New String() {"@itcatcd", "@itnaturecd", "@items_category_set_id"}, _
                                                                                   New Object() {"", itemNature, 0})
                        Dim destinationSubCategoriesMaster As DataTable = GetGmkTable(conn, tran, "p_inventory_category_combo_items_subcat", _
                                                                                       New String() {"@itsubcatcd", "@itnaturecd", "@items_category_set_id", "@logempcd"}, _
                                                                                       New Object() {"", itemNature, 0, userId})
                        Dim destinationGroupsMaster As DataTable = GetGmkTable(conn, tran, "p_inventory_category_combo_items_group", _
                                                                                 New String() {"@itgroupcd", "@itnaturecd", "@items_category_set_id", "@logempcd"}, _
                                                                                 New Object() {"", itemNature, 0, userId})
                        Dim destinationSubsMaster As DataTable = GetGmkTable(conn, tran, "p_inventory_category_Combo_items_sub", _
                                                                               New String() {"@itnaturecd", "@items_category_set_id"}, _
                                                                               New Object() {itemNature, 0})
                        Dim destinationTypesMaster As DataTable = GetGmkTable(conn, tran, "p_inventory_category_combo_items_type", _
                                                                                New String() {"@ittypecd", "@itnaturecd", "@items_category_set_id", "@logempcd"}, _
                                                                                New Object() {"", itemNature, 0, userId})
                        Dim destinationSubs2Master As DataTable = GetGmkTable(conn, tran, "p_inventory_category_Combo_items_sub2", _
                                                                                New String() {"@itsubcd2", "@itnaturecd", "@items_category_set_id"}, _
                                                                                New Object() {"", itemNature, 0})
                        Dim destinationSubGroups As DataTable = GetGmkTable(conn, tran, "p_inventory_category_combo_items_sub_group2", _
                                                                             New String() {"@itnaturecd", "@items_category_set_id"}, _
                                                                             New Object() {itemNature, 0})
                        Dim destinationCategories As DataTable = GetGmkTable(conn, tran, "p_inventory_category_select_items_category", _
                                                                               New String() {"@items_category_id", "@itcd", "@logempcd"}, _
                                                                               New Object() {0, itemCode, userId})
                        Dim destinationLookupTypes As DataTable = GetGmkTable(conn, tran, "p_inventory_category_select_lookup_type", _
                                                                                New String() {"@lookup_id", "@logempcd"}, _
                                                                                New Object() {0, userId})
                        Dim destinationLookupValues As DataTable = GetGmkTable(conn, tran, "p_inventory_category_select_lookup_values", _
                                                                                 New String() {"@lookup_value_id", "@logempcd"}, _
                                                                                 New Object() {0, userId})
                        Dim destinationProperties As DataTable = GetGmkTable(conn, tran, "p_inventory_category_select_items_properties", _
                                                                                New String() {"@items_properties_id", "@itcd", "@logempcd"}, _
                                                                                New Object() {0, itemCode, userId})

                        For Each sourceRow As DataRow In sourceCategories.Rows
                            Dim sourceSetId As Long = ReadLong(sourceRow, "items_category_set_id")
                            If sourceSetId = 0 Then Throw New Exception("พบ Category row ที่ไม่มี ITEMS CATEGORY")

                            Dim sourceSet As DataRow = FindById(sourceSets, "items_category_set_id", sourceSetId)
                            If sourceSet Is Nothing Then Throw New Exception("ไม่พบชื่อ ITEMS CATEGORY ของ ID " & sourceSetId.ToString() & " ใน ESH")

                            Dim setName As String = ReadText(sourceSet, "items_category_set_name")
                            Dim destinationSet As DataRow = FindByText(destinationSets, "items_category_set_name", setName)
                            If destinationSet Is Nothing Then Throw New Exception("ไม่พบ ITEMS CATEGORY '" & setName & "' ใน GMK")
                            Dim destinationSetId As Long = ReadLong(destinationSet, "items_category_set_id")

                            Dim destinationSubGroup2 As Object = DBNull.Value
                            Dim sourceSubGroup2Id As Long = ReadLong(sourceRow, "items_sub_group2_id")
                            If sourceSubGroup2Id <> 0 Then
                                Dim sourceSubGroup2 As DataRow = FindById(sourceSubGroups, "items_sub_group2_id", sourceSubGroup2Id)
                                If sourceSubGroup2 Is Nothing Then
                                    result.Warnings.Add("ไม่พบชื่อ ITEM SUB GROUP 2 ของ ID " & sourceSubGroup2Id.ToString() & " ใน ESH; ส่งค่าเป็นว่าง")
                                Else
                                    Dim subGroupName As String = ReadFirstText(sourceSubGroup2, "items_sub_group2_desc", "items_sub_group_desc", "items_sub_group2_code")
                                    Dim destinationSubGroup As DataRow = FindByText(destinationSubGroups, "items_sub_group2_desc", subGroupName)
                                    If destinationSubGroup Is Nothing Then destinationSubGroup = FindByText(destinationSubGroups, "items_sub_group_desc", subGroupName)
                                    If destinationSubGroup Is Nothing Then
                                        result.Warnings.Add("ไม่พบ ITEM SUB GROUP 2 '" & subGroupName & "' ใน GMK; ส่งค่าเป็นว่าง")
                                    Else
                                        destinationSubGroup2 = ReadLong(destinationSubGroup, "items_sub_group2_id")
                                    End If
                                End If
                            End If

                            Dim existingCategory As DataRow = FindById(destinationCategories, "items_category_set_id", destinationSetId)
                            Dim categoryCodeWarning As String = ""
                            Dim mappedCategoryCode As Object = MapCategoryCode(sourceRow, sourceCategoriesMaster, destinationCategoriesMaster, "itcatcd", "itcatdesc", "itcatcd_user", "KNIT CATEGORY", categoryCodeWarning)
                            If categoryCodeWarning <> "" Then result.Warnings.Add(categoryCodeWarning)
                            categoryCodeWarning = ""
                            Dim mappedSubCategoryCode As Object = MapCategoryCode(sourceRow, sourceSubCategoriesMaster, destinationSubCategoriesMaster, "itsubcatcd", "itsubcatdesc", "itsubcatcd_user", "KNIT SUB", categoryCodeWarning)
                            If categoryCodeWarning <> "" Then result.Warnings.Add(categoryCodeWarning)
                            categoryCodeWarning = ""
                            Dim mappedGroupCode As Object = MapCategoryCode(sourceRow, sourceGroupsMaster, destinationGroupsMaster, "itgroupcd", "itgroupdesc", "itgroupcd_user", "FABRIC GROUP", categoryCodeWarning)
                            If categoryCodeWarning <> "" Then result.Warnings.Add(categoryCodeWarning)
                            categoryCodeWarning = ""
                            Dim mappedSubCode As Object = MapCategoryCode(sourceRow, sourceSubsMaster, destinationSubsMaster, "itsubcd", "itsubdesc", "itsubcd_user", "FABRIC SUB GROUP", categoryCodeWarning)
                            If categoryCodeWarning <> "" Then result.Warnings.Add(categoryCodeWarning)
                            categoryCodeWarning = ""
                            Dim mappedTypeCode As Object = MapCategoryCode(sourceRow, sourceTypesMaster, destinationTypesMaster, "ittypecd", "ittypedesc", "ittypecd_user", "FIBRE TYPE", categoryCodeWarning)
                            If categoryCodeWarning <> "" Then result.Warnings.Add(categoryCodeWarning)
                            categoryCodeWarning = ""
                            Dim mappedSub2Code As Object = MapCategoryCode(sourceRow, sourceSubs2Master, destinationSubs2Master, "itsubcd2", "itsubdesc2", "itsubcd2_user", "FIBRE SUB", categoryCodeWarning)
                            If categoryCodeWarning <> "" Then result.Warnings.Add(categoryCodeWarning)

                            SaveGmkCategory(conn, tran, sourceRow, existingCategory, destinationSetId, destinationSubGroup2, _
                                            mappedCategoryCode, mappedSubCategoryCode, mappedGroupCode, mappedSubCode, mappedTypeCode, mappedSub2Code, _
                                            itemCode, itemNature, userId)
                            If existingCategory Is Nothing Then
                                result.CategoriesInserted += 1
                            Else
                                result.CategoriesUpdated += 1
                            End If
                        Next

                        Dim sourceGmkFamilyProperty As DataRow = FindPropertyByLookupType(sourceProperties, sourceLookupTypes, _
                                                                                             GmkFamilyLookupType, GmkFamilyLookupName)
                        If sourceGmkFamilyProperty Is Nothing Then
                            result.Warnings.Add("ยังไม่ได้กำหนด Design Family Name GMK ใน ESH; จะไม่เปลี่ยนแปลง Design Family Name เดิมใน GMK")
                        Else
                            SyncGmkFamilyName(sourceGmkFamilyProperty, sourceLookupTypes, sourceLookupValues, _
                                              destinationLookupTypes, destinationLookupValues, destinationProperties, _
                                              conn, tran, itemCode, userId, result)
                        End If

                        For Each sourceProperty As DataRow In sourceProperties.Rows
                            Dim sourceLookupId As Long = ReadLong(sourceProperty, "lookup_id")
                            Dim sourceValueId As Long = ReadLong(sourceProperty, "lookup_value_id")
                            If sourceLookupId = 0 OrElse sourceValueId = 0 Then
                                result.Warnings.Add("ข้าม Property ที่ไม่มี Lookup ID หรือ Value ID")
                                Continue For
                            End If

                            Dim sourceLookup As DataRow = FindById(sourceLookupTypes, "lookup_id", sourceLookupId)
                            Dim sourceLookupValue As DataRow = FindById(sourceLookupValues, "lookup_value_id", sourceValueId)
                            If sourceLookup Is Nothing OrElse sourceLookupValue Is Nothing Then
                                result.Warnings.Add("ไม่พบชื่อ Lookup/Value ของ Property ID " & sourceLookupId.ToString() & "/" & sourceValueId.ToString() & " ใน ESH")
                                Continue For
                            End If

                            Dim sourceLookupType As String = ReadText(sourceLookup, "lookup_type")
                            Dim sourceLookupName As String = ReadFirstText(sourceLookup, "lookup_name", "lookup_type")
                            If IsFamilyLookupType(sourceLookupType, sourceLookupName) Then
                                ' The legacy ESH family name must never be sent to GMK.
                                ' The GMK-specific family name was synchronized above.
                                Continue For
                            End If

                            Dim lookupName As String = ReadFirstText(sourceProperty, "lookup_name")
                            If lookupName = "" Then lookupName = ReadFirstText(sourceLookup, "lookup_name", "lookup_type")
                            Dim lookupValue As String = ReadFirstText(sourceProperty, "lookup_value")
                            If lookupValue = "" Then lookupValue = ReadFirstText(sourceLookupValue, "lookup_value", "value_name")
                            Dim destinationLookup As DataRow = FindByText(destinationLookupTypes, "lookup_name", lookupName)
                            If destinationLookup Is Nothing Then
                                result.Warnings.Add("ไม่พบ Lookup '" & lookupName & "' ใน GMK")
                                Continue For
                            End If

                            Dim destinationLookupId As Long = ReadLong(destinationLookup, "lookup_id")
                            Dim destinationValue As DataRow = FindLookupValue(destinationLookupValues, destinationLookupId, lookupValue)
                            If destinationValue Is Nothing Then
                                result.Warnings.Add("ไม่พบ Lookup/Value '" & lookupName & " / " & lookupValue & "' ใน GMK")
                                Continue For
                            End If
                            Dim destinationValueId As Long = ReadLong(destinationValue, "lookup_value_id")
                            Dim existingProperty As DataRow = FindProperty(destinationProperties, destinationLookupId, destinationValueId)
                            SaveGmkProperty(conn, tran, sourceProperty, existingProperty, destinationLookupId, destinationValueId, itemCode, userId)
                            If existingProperty Is Nothing Then
                                result.PropertiesInserted += 1
                            Else
                                result.PropertiesUpdated += 1
                            End If
                        Next

                        tran.Commit()
                        result.Success = True
                    Catch
                        Try
                            tran.Rollback()
                        Catch
                        End Try
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            result.Success = False
            result.Message = ex.Message
        End Try
        Return result
    End Function

    Private Function GmkConnectionString() As String
        Dim databaseName As String = "Gemmasoft"
        If classConnection.database.Trim().ToLower().EndsWith("test") Then databaseName = "gemmasoftTest"
        Return "Data Source=" & GmkServer & ";Initial Catalog=" & databaseName & ";User ID=" & GmkUserId & ";pwd=" & GmkPassword & ";Connect Timeout=15"
    End Function

    Private Function GmkDesignExists(ByVal conn As SqlConnection, ByVal tran As SqlTransaction, ByVal itemCode As String) As Boolean
        Dim dt As DataTable = GetGmkTable(conn, tran, "p_design_master_new_pkg_select_master_record", _
                                          New String() {"@p_item_id", "@p_design_no"}, New Object() {DBNull.Value, itemCode})
        For Each row As DataRow In dt.Rows
            If String.Equals(ReadFirstText(row, "dm_design_no"), itemCode, StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function

    Private Function GetGmkTable(ByVal conn As SqlConnection, ByVal tran As SqlTransaction, ByVal procedureName As String, _
                                 ByVal parameterNames As String(), ByVal parameterValues As Object()) As DataTable
        Using command As New SqlCommand(procedureName, conn, tran)
            command.CommandType = CommandType.StoredProcedure
            For index As Integer = 0 To parameterNames.Length - 1
                command.Parameters.AddWithValue(parameterNames(index), If(parameterValues(index) Is Nothing, DBNull.Value, parameterValues(index)))
            Next
            Dim table As New DataTable()
            Using adapter As New SqlDataAdapter(command)
                adapter.Fill(table)
            End Using
            Return table
        End Using
    End Function

    Private Sub SaveGmkCategory(ByVal conn As SqlConnection, ByVal tran As SqlTransaction, ByVal sourceRow As DataRow, _
                                ByVal existingRow As DataRow, ByVal destinationSetId As Long, ByVal destinationSubGroup2 As Object, _
                                ByVal mappedCategoryCode As Object, ByVal mappedSubCategoryCode As Object, ByVal mappedGroupCode As Object, _
                                ByVal mappedSubCode As Object, ByVal mappedTypeCode As Object, ByVal mappedSub2Code As Object, _
                                ByVal itemCode As String, ByVal itemNature As String, ByVal userId As String)
        Dim procedureName As String = If(existingRow Is Nothing, "p_inventory_category_insert_items_category", "p_inventory_category_update_items_category")
        Using command As New SqlCommand(procedureName, conn, tran)
            command.CommandType = CommandType.StoredProcedure
            command.Parameters.AddWithValue("@items_category_id", If(existingRow Is Nothing, 0, ReadLong(existingRow, "items_category_id")))
            command.Parameters.AddWithValue("@items_category_set_id", destinationSetId)
            command.Parameters.AddWithValue("@itcd", itemCode)
            command.Parameters.AddWithValue("@itcatcd", mappedCategoryCode)
            command.Parameters.AddWithValue("@itsubcatcd", mappedSubCategoryCode)
            command.Parameters.AddWithValue("@itgroupcd", mappedGroupCode)
            command.Parameters.AddWithValue("@itsubcd", mappedSubCode)
            command.Parameters.AddWithValue("@items_sub_group2_id", destinationSubGroup2)
            command.Parameters.AddWithValue("@ittypecd", mappedTypeCode)
            command.Parameters.AddWithValue("@itsubcd2", mappedSub2Code)
            command.Parameters.AddWithValue("@creation_date", If(existingRow Is Nothing, DateTime.Now, ToDbValue(existingRow, "creation_date", DateTime.Now)))
            command.Parameters.AddWithValue("@created_by", If(existingRow Is Nothing, userId, ToDbValue(existingRow, "created_by", userId)))
            command.Parameters.AddWithValue("@last_modified_date", DateTime.Now)
            command.Parameters.AddWithValue("@last_modified_by", userId)
            command.Parameters.AddWithValue("@category_enabled", If(ReadFirstText(sourceRow, "category_enabled") = "", "Y", ReadFirstText(sourceRow, "category_enabled")))
            command.Parameters.AddWithValue("@itnaturecd", If(String.IsNullOrWhiteSpace(itemNature), "FABRIC", itemNature))
            command.Parameters.AddWithValue("@empcd", userId)
            command.CommandTimeout = 360
            command.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub SaveGmkProperty(ByVal conn As SqlConnection, ByVal tran As SqlTransaction, ByVal sourceRow As DataRow, _
                                ByVal existingRow As DataRow, ByVal destinationLookupId As Long, ByVal destinationValueId As Long, _
                                ByVal itemCode As String, ByVal userId As String)
        Dim procedureName As String = If(existingRow Is Nothing, "p_inventory_category_insert_items_properties", "p_inventory_category_update_items_properties")
        Using command As New SqlCommand(procedureName, conn, tran)
            command.CommandType = CommandType.StoredProcedure
            command.Parameters.AddWithValue("@items_properties_id", If(existingRow Is Nothing, 0, ReadLong(existingRow, "items_properties_id")))
            command.Parameters.AddWithValue("@itcd", itemCode)
            command.Parameters.AddWithValue("@lookup_id", destinationLookupId)
            command.Parameters.AddWithValue("@lookup_value_id", destinationValueId)
            command.Parameters.AddWithValue("@items_properties_enabled", If(ReadFirstText(sourceRow, "items_properties_enabled") = "", "Y", ReadFirstText(sourceRow, "items_properties_enabled")))
            command.Parameters.AddWithValue("@empcd", userId)
            command.CommandTimeout = 360
            command.ExecuteNonQuery()
        End Using
    End Sub

    Private Function FindById(ByVal table As DataTable, ByVal idColumn As String, ByVal id As Long) As DataRow
        If table Is Nothing OrElse Not table.Columns.Contains(idColumn) Then Return Nothing
        For Each row As DataRow In table.Rows
            If ReadLong(row, idColumn) = id Then Return row
        Next
        Return Nothing
    End Function

    Private Function FindByText(ByVal table As DataTable, ByVal preferredColumn As String, ByVal text As String) As DataRow
        If table Is Nothing Then Return Nothing
        For Each row As DataRow In table.Rows
            If String.Equals(ReadFirstText(row, preferredColumn), text, StringComparison.OrdinalIgnoreCase) Then Return row
        Next
        Return Nothing
    End Function

    Private Function MapCategoryCode(ByVal sourceRow As DataRow, ByVal sourceMaster As DataTable, ByVal destinationMaster As DataTable, _
                                     ByVal codeColumn As String, ByVal descriptionColumn As String, ByVal userCodeColumn As String, _
                                     ByVal fieldLabel As String, ByRef warning As String) As Object
        warning = ""
        Dim sourceCode As String = ReadText(sourceRow, codeColumn)
        If sourceCode = "" OrElse sourceCode = "0" Then Return DBNull.Value

        Dim sourceMasterRow As DataRow = FindByText(sourceMaster, codeColumn, sourceCode)
        If sourceMasterRow Is Nothing Then
            warning = "ไม่พบ " & fieldLabel & " Code '" & sourceCode & "' ใน ESH Master; ส่งค่าเป็นว่าง"
            Return DBNull.Value
        End If

        Dim destinationRow As DataRow = FindByText(destinationMaster, codeColumn, sourceCode)
        If destinationRow Is Nothing Then
            Dim sourceUserCode As String = ReadText(sourceMasterRow, userCodeColumn)
            If sourceUserCode <> "" Then destinationRow = FindByText(destinationMaster, codeColumn, sourceUserCode)
        End If
        If destinationRow Is Nothing Then
            Dim sourceDescription As String = ReadFirstText(sourceMasterRow, descriptionColumn)
            If sourceDescription <> "" Then destinationRow = FindByText(destinationMaster, descriptionColumn, sourceDescription)
        End If

        If destinationRow Is Nothing Then
            warning = "ไม่พบ " & fieldLabel & " '" & ReadFirstText(sourceMasterRow, descriptionColumn, codeColumn) & "' ใน GMK; ส่งค่าเป็นว่าง"
            Return DBNull.Value
        End If

        Dim destinationCode As String = ReadText(destinationRow, codeColumn)
        If destinationCode = "" OrElse destinationCode = "0" Then Return DBNull.Value
        Return destinationCode
    End Function

    Private Function FindLookupValue(ByVal table As DataTable, ByVal lookupId As Long, ByVal lookupValue As String) As DataRow
        If table Is Nothing Then Return Nothing
        For Each row As DataRow In table.Rows
            If ReadLong(row, "lookup_id") = lookupId AndAlso _
               (String.Equals(ReadFirstText(row, "lookup_value", "value_name"), lookupValue, StringComparison.OrdinalIgnoreCase) OrElse _
                String.Equals(ReadFirstText(row, "lookup_value_code", "value_code"), lookupValue, StringComparison.OrdinalIgnoreCase)) Then Return row
        Next
        Return Nothing
    End Function

    Private Function FindLookupType(ByVal table As DataTable, ByVal lookupType As String, ByVal lookupName As String) As DataRow
        If table Is Nothing Then Return Nothing
        For Each row As DataRow In table.Rows
            If String.Equals(ReadText(row, "lookup_type"), lookupType, StringComparison.OrdinalIgnoreCase) OrElse _
               String.Equals(ReadText(row, "lookup_name"), lookupName, StringComparison.OrdinalIgnoreCase) Then Return row
        Next
        Return Nothing
    End Function

    Private Function FindPropertyByLookupType(ByVal properties As DataTable, ByVal lookupTypes As DataTable, _
                                              ByVal lookupType As String, ByVal lookupName As String) As DataRow
        If properties Is Nothing Then Return Nothing
        For Each propertyRow As DataRow In properties.Rows
            Dim lookupTypeRow As DataRow = FindById(lookupTypes, "lookup_id", ReadLong(propertyRow, "lookup_id"))
            If lookupTypeRow IsNot Nothing AndAlso IsFamilyLookupType(ReadText(lookupTypeRow, "lookup_type"), _
                                                                       ReadText(lookupTypeRow, "lookup_name")) AndAlso _
               (String.Equals(ReadText(lookupTypeRow, "lookup_type"), lookupType, StringComparison.OrdinalIgnoreCase) OrElse _
                String.Equals(ReadText(lookupTypeRow, "lookup_name"), lookupName, StringComparison.OrdinalIgnoreCase)) Then
                Return propertyRow
            End If
        Next
        Return Nothing
    End Function

    Private Function IsFamilyLookupType(ByVal lookupType As String, ByVal lookupName As String) As Boolean
        Return String.Equals(lookupType, LegacyFamilyLookupType, StringComparison.OrdinalIgnoreCase) OrElse _
               String.Equals(lookupType, GmkFamilyLookupType, StringComparison.OrdinalIgnoreCase) OrElse _
               String.Equals(lookupName, "DESIGN FAMILY NAME", StringComparison.OrdinalIgnoreCase) OrElse _
               String.Equals(lookupName, GmkFamilyLookupName, StringComparison.OrdinalIgnoreCase)
    End Function

    Private Sub SyncGmkFamilyName(ByVal sourceProperty As DataRow, ByVal sourceLookupTypes As DataTable, _
                                  ByVal sourceLookupValues As DataTable, ByVal destinationLookupTypes As DataTable, _
                                  ByVal destinationLookupValues As DataTable, ByVal destinationProperties As DataTable, _
                                  ByVal conn As SqlConnection, ByVal tran As SqlTransaction, ByVal itemCode As String, _
                                  ByVal userId As String, ByVal result As ItemsCategorySyncResult)
        Dim sourceLookupId As Long = ReadLong(sourceProperty, "lookup_id")
        Dim sourceValueId As Long = ReadLong(sourceProperty, "lookup_value_id")
        Dim sourceLookupValue As DataRow = FindById(sourceLookupValues, "lookup_value_id", sourceValueId)
        If sourceLookupId = 0 OrElse sourceValueId = 0 OrElse sourceLookupValue Is Nothing Then
            result.Warnings.Add("Design Family Name GMK ยังไม่มีค่าใน ESH; จะไม่เปลี่ยนแปลง Design Family Name เดิมใน GMK")
            Return
        End If

        Dim destinationLookup As DataRow = FindLookupType(destinationLookupTypes, DestinationFamilyLookupType, "DESIGN FAMILY NAME")
        If destinationLookup Is Nothing Then
            result.Warnings.Add("ไม่พบ Lookup 'DESIGN FAMILY NAME' ใน GMK; จะไม่เปลี่ยนแปลงค่าเดิม")
            Return
        End If

        Dim destinationLookupId As Long = ReadLong(destinationLookup, "lookup_id")
        Dim sourceLookupValueText As String = ReadFirstText(sourceLookupValue, "lookup_value", "value_name", "lookup_value_code", "value_code")
        Dim destinationValue As DataRow = FindLookupValue(destinationLookupValues, destinationLookupId, sourceLookupValueText)
        If destinationValue Is Nothing Then
            result.Warnings.Add("ไม่พบ Design Family Name GMK ค่า '" & sourceLookupValueText & "' ใน GMK; จะไม่เปลี่ยนแปลงค่าเดิม")
            Return
        End If

        Dim destinationValueId As Long = ReadLong(destinationValue, "lookup_value_id")
        Dim existingProperty As DataRow = FindFirstProperty(destinationProperties, destinationLookupId)
        SaveGmkProperty(conn, tran, sourceProperty, existingProperty, destinationLookupId, destinationValueId, itemCode, userId)
        If existingProperty Is Nothing Then
            result.PropertiesInserted += 1
        Else
            result.PropertiesUpdated += 1
        End If
    End Sub

    Private Function FindFirstProperty(ByVal table As DataTable, ByVal lookupId As Long) As DataRow
        If table Is Nothing Then Return Nothing
        For Each row As DataRow In table.Rows
            If ReadLong(row, "lookup_id") = lookupId Then Return row
        Next
        Return Nothing
    End Function

    Private Function FindProperty(ByVal table As DataTable, ByVal lookupId As Long, ByVal valueId As Long) As DataRow
        If table Is Nothing Then Return Nothing
        For Each row As DataRow In table.Rows
            If ReadLong(row, "lookup_id") = lookupId AndAlso ReadLong(row, "lookup_value_id") = valueId Then Return row
        Next
        Return Nothing
    End Function

    Private Function ReadLong(ByVal row As DataRow, ByVal columnName As String) As Long
        If row Is Nothing OrElse Not row.Table.Columns.Contains(columnName) OrElse row.IsNull(columnName) Then Return 0
        Dim value As Long
        If Long.TryParse(Convert.ToString(row(columnName)), value) Then Return value
        Return 0
    End Function

    Private Function ReadText(ByVal row As DataRow, ByVal columnName As String) As String
        If row Is Nothing OrElse Not row.Table.Columns.Contains(columnName) OrElse row.IsNull(columnName) Then Return ""
        Return Convert.ToString(row(columnName)).Trim()
    End Function

    Private Function ReadFirstText(ByVal row As DataRow, ParamArray columnNames As String()) As String
        For Each columnName As String In columnNames
            If row IsNot Nothing AndAlso row.Table.Columns.Contains(columnName) Then
                Dim value As String = ReadText(row, columnName)
                If value <> "" Then Return value
            End If
        Next
        Return ""
    End Function

    Private Function ToDbValue(ByVal row As DataRow, ByVal columnName As String, Optional ByVal fallback As Object = Nothing) As Object
        If row Is Nothing OrElse Not row.Table.Columns.Contains(columnName) OrElse row.IsNull(columnName) Then
            If fallback Is Nothing Then Return DBNull.Value
            Return fallback
        End If
        Return row(columnName)
    End Function

    Public Function GetDefaultItemsCategory(Optional ByRef Int32itemsCategoryId As Int32 = 0, Optional ByRef StrItcd As String = "", Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_get_default_master_items_category"
        comm.Parameters.AddWithValue("@items_category_id", Int32itemsCategoryId)
        comm.Parameters.AddWithValue("@itcd", StrItcd)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function
    Public Function VerifyDesignRemoved(Optional ByVal strDesignNo As String = "", Optional ByVal Stritem_disabled As String = "N") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_verify_design_removed"
        comm.Parameters.AddWithValue("@design_no", strDesignNo)
        comm.Parameters.AddWithValue("@item_disabled", Stritem_disabled)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()  'Sitthana 20190325
        Return dt
    End Function

    Public Function GetItemNature(Optional ByVal Stritnaturecd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_items_nature_select"
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()  'Sitthana 20190325
        Return dt
    End Function

    Public Function GetItemsCategorySet(Optional ByRef Stritems_category_set_id As Int32 = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_items_category_set"
        comm.Parameters.AddWithValue("@items_category_set_id", Stritems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetItemsCategory(Optional ByRef Int32itemsCategoryId As Int32 = 0, Optional ByRef StrItcd As String = "", Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_items_category"
        comm.Parameters.AddWithValue("@items_category_id", Int32itemsCategoryId)
        comm.Parameters.AddWithValue("@itcd", StrItcd)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function
    Public Function GetLookUpTypeAndvalues(Optional ByRef Int64lookupid As Int64 = 0, Optional ByRef Strlogempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_lookup_type_and_values"
        comm.Parameters.AddWithValue("@lookup_id", Int64lookupid)
        comm.Parameters.AddWithValue("@logempcd", Strlogempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    'Table Lookup
    Public Function getMasterLookupValueByValueType(ByRef pLookupType As String, pForFilter As String) As DataTable
        'Writen By : Sitthana Boonlom 20200622
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "P_MASTER_COMBO_PKG_select_lookup_value_by_value_type"
        comm.Parameters.AddWithValue("@p_lookup_type", pLookupType)
        comm.Parameters.AddWithValue("@p_for_filter", pForFilter)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function
    Public Function GetLookUpType(Optional ByRef Int64lookupid As Int64 = 0, Optional ByRef Strlogempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_lookup_type"
        comm.Parameters.AddWithValue("@lookup_id", Int64lookupid)
        comm.Parameters.AddWithValue("@logempcd", Strlogempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function
    Public Function GetLookUpValues(Optional ByRef Int64lookupvalueid As Int64 = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_lookup_values"
        'comm.Parameters.AddWithValue("@lookup_id", Int64lookupid)
        comm.Parameters.AddWithValue("@lookup_value_id", Int64lookupvalueid)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function
    Public Function GetLookUpValuesOnlyActived(Optional ByRef Int64lookupvalueid As Int64 = 0, Optional ByRef logempcd As String = "") As DataTable
        'Sitthana 20230911 modify from GetLookUpValues
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_lookup_values_OnlyActive"
        'comm.Parameters.AddWithValue("@lookup_id", Int64lookupid)
        comm.Parameters.AddWithValue("@lookup_value_id", Int64lookupvalueid)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    'Master Data
    Public Function getMasterItemsCategory(ByRef pItnatureCd As String, pForFilter As String) As DataTable
        'Writen By : Sitthana Boonlom 20200622
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "P_MASTER_COMBO_PKG_select_items_category"
        comm.Parameters.AddWithValue("@p_itnaturecd", pItnatureCd)
        comm.Parameters.AddWithValue("@p_for_filter", pForFilter)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function
    Public Function getMasterItemsSubcategory(ByRef pItnatureCd As String, pForFilter As String) As DataTable
        'Writen By : Sitthana Boonlom 20200708
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "P_MASTER_COMBO_PKG_select_items_subcategory"
        comm.Parameters.AddWithValue("@p_itnaturecd", pItnatureCd)
        comm.Parameters.AddWithValue("@p_for_filter", pForFilter)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function
    Public Function getMasterItemsGroup(ByRef pItnatureCd As String, pForFilter As String) As DataTable
        'Writen By : Sitthana Boonlom 20200622
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "P_MASTER_COMBO_PKG_select_items_group"
        comm.Parameters.AddWithValue("@p_itnaturecd", pItnatureCd)
        comm.Parameters.AddWithValue("@p_for_filter", pForFilter)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function
    Public Function getMasterItemsSubgroup(ByRef pItnatureCd As String, pForFilter As String) As DataTable
        'Writen By : Sitthana Boonlom 20200708
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "P_MASTER_COMBO_PKG_select_items_subgroup"
        comm.Parameters.AddWithValue("@p_itnaturecd", pItnatureCd)
        comm.Parameters.AddWithValue("@p_for_filter", pForFilter)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetCbolookupCode(Optional ByRef Int64lookupid As Int64 = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_cbo_look_up"
        comm.Parameters.AddWithValue("@lookup_id", Int64lookupid)
        'comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetCbolookupCodeOnlyActived(Optional ByRef Int64lookupid As Int64 = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_cbo_look_up_OnlyActive"
        comm.Parameters.AddWithValue("@lookup_id", Int64lookupid)
        'comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetItemsProPerties(Optional ByRef Int64items_properties_id As Int64 = 0, Optional ByRef StrItcd As String = "", Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_items_properties"
        comm.Parameters.AddWithValue("@items_properties_id", Int64items_properties_id)
        comm.Parameters.AddWithValue("@itcd", StrItcd)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetItemsCat(Optional ByRef StrItcatcd As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_items_cat"
        comm.Parameters.AddWithValue("@itcatcd", StrItcatcd)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetComboItemsCat(Optional ByRef StrItcatcd As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0) As DataTable
        'Modify By Sitthana 20171219
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_Combo_items_cat"
        comm.Parameters.AddWithValue("@itcatcd", StrItcatcd)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetItemsSubCat(Optional ByRef Stritsubcatcd As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_items_subcat"
        comm.Parameters.AddWithValue("@itsubcatcd", Stritsubcatcd)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function getComboItemsSubCat(Optional ByRef Stritsubcatcd As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0, Optional ByRef logempcd As String = "") As DataTable
        'Modify By Sitthana 20171219
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_combo_items_subcat"
        comm.Parameters.AddWithValue("@itsubcatcd", Stritsubcatcd)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetItemsGroup(Optional ByRef StrItgroupcd As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_items_group"
        comm.Parameters.AddWithValue("@itgroupcd", StrItgroupcd)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function getComboItemsGroup(Optional ByRef StrItgroupcd As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0, Optional ByRef logempcd As String = "") As DataTable
        'Modify By Sitthana 20171219
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_combo_items_group"
        comm.Parameters.AddWithValue("@itgroupcd", StrItgroupcd)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function getComboItemsSubGroup2(Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0) As DataTable
        'Create By Sitthana 20171219
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_combo_items_sub_group2"
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetItemsSub(Optional ByRef Stritsubcd As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_items_sub"
        comm.Parameters.AddWithValue("@itsubcd", Stritsubcd)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function getComboItemsSub(Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0) As DataTable
        'Modify By Sitthana 20171219
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_Combo_items_sub"
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetItemsType(Optional ByRef Strittypecd As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_items_type"
        comm.Parameters.AddWithValue("@ittypecd", Strittypecd)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetComboItemsType(Optional ByRef Strittypecd As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0, Optional ByRef logempcd As String = "") As DataTable
        'Modify By Sitthana 20171219
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_combo_items_type"
        comm.Parameters.AddWithValue("@ittypecd", Strittypecd)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetItemsSub2(Optional ByRef Stritsubcd2 As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0, Optional ByRef logempcd As String = "") As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_items_sub2"
        comm.Parameters.AddWithValue("@itsubcd2", Stritsubcd2)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        comm.Parameters.AddWithValue("@logempcd", logempcd)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function getComboItemsSub2(Optional ByRef Stritsubcd2 As String = "", Optional ByRef Stritnaturecd As String = "", Optional ByRef Intitems_category_set_id As Integer = 0) As DataTable
        'Modify By Sitthana 20171219
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_Combo_items_sub2"
        comm.Parameters.AddWithValue("@itsubcd2", Stritsubcd2)
        comm.Parameters.AddWithValue("@itnaturecd", Stritnaturecd)
        comm.Parameters.AddWithValue("@items_category_set_id", Intitems_category_set_id)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function GetApplication() As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandText = CommandType.StoredProcedure
        comm.CommandText = "p_inventory_category_select_application"


        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt

    End Function

    Public Function SaveItemDisible(ByRef DM As classMasterUpdate.DM, ByRef ItemsCategory_Header As ItemsCategory_Header, ByRef ItemsProperties_Header As ItemsProperties_Header, ByVal dvItemsCategory_add As DataView, ByVal dvItemsCategory_upd As DataView, ByVal dvItemsCategory_del As DataView, ByVal dvItemsProperties_add As DataView, ByVal dvItemsProperties_upd As DataView, ByVal dvItemsProperties_del As DataView, ByVal clsuser As classUserInfo) As Boolean
        Dim config As New clsConfig
        Dim conn As New SqlConnection((New classConnection).connection)
        conn.Open()
        Dim tran As SqlTransaction = conn.BeginTransaction
        Dim comm As New SqlCommand("", conn)
        Dim i As Integer = 0
        Dim j As Integer = 0
        Dim strLotNo As String = ""
        Dim Action As String = ""
        comm.Transaction = tran
        comm.CommandType = CommandType.StoredProcedure

        comm.CommandText = "p_inventory_category_update_items"
        With DM
            comm.Parameters.Clear()
            comm.Parameters.AddWithValue("@itcd", ItemsCategory_Header.itcd)
            comm.Parameters.AddWithValue("@item_disabled", DM.h37_item_disabled)
            comm.Parameters.AddWithValue("@dm_remark", DM.h38_dm_remark)
            comm.Parameters.AddWithValue("@empcd", clsuser.UserID)
        End With
        Dim dadm = New SqlDataAdapter(comm)
        Dim dtdm = New DataTable
        Try
            dadm.Fill(dtdm)
        Catch ex As Exception
            ItemsCategory_Header.msgerr = ex.Message
            tran.Rollback()
            conn.Close()  'Sitthana 20190325
            Return False
        End Try


        tran.Commit()
        conn.Close()  'Sitthana 20190325
        Return True

    End Function

    Public Function ItemsCategorySave(ByRef DM As classMasterUpdate.DM, ByRef ItemsCategory_Header As ItemsCategory_Header, ByRef ItemsProperties_Header As ItemsProperties_Header, ByVal dvItemsCategory_add As DataView, ByVal dvItemsCategory_upd As DataView, ByVal dvItemsCategory_del As DataView, ByVal dvItemsProperties_add As DataView, ByVal dvItemsProperties_upd As DataView, ByVal dvItemsProperties_del As DataView, ByVal clsuser As classUserInfo) As Boolean
        Dim config As New clsConfig
        Dim conn As New SqlConnection((New classConnection).connection)
        conn.Open()
        Dim tran As SqlTransaction = conn.BeginTransaction
        Dim comm As New SqlCommand("", conn)
        Dim i As Integer = 0
        Dim j As Integer = 0
        Dim strLotNo As String = ""
        Dim Action As String = ""
        comm.Transaction = tran
        comm.CommandType = CommandType.StoredProcedure

        comm.CommandText = "p_inventory_category_update_items"
        With DM
            comm.Parameters.Clear()
            comm.Parameters.AddWithValue("@itcd", ItemsCategory_Header.itcd)
            comm.Parameters.AddWithValue("@item_disabled", DM.h37_item_disabled)
            comm.Parameters.AddWithValue("@dm_remark", DM.h38_dm_remark)
            comm.Parameters.AddWithValue("@empcd", clsuser.UserID)
        End With
        Dim dadm = New SqlDataAdapter(comm)
        Dim dtdm = New DataTable
        Try
            dadm.Fill(dtdm)
        Catch ex As Exception
            ItemsCategory_Header.msgerr = ex.Message
            tran.Rollback()
            conn.Close()  'Sitthana 20190325
            Return False
        End Try


        comm.CommandText = "p_inventory_category_insert_items_category"
        i = 0
        For i = 0 To dvItemsCategory_add.Count - 1
            With dvItemsCategory_add
                comm.Parameters.Clear()
                comm.Parameters.AddWithValue("@items_category_id", ItemsCategory_Header.items_category_id) '= 0
                comm.Parameters.AddWithValue("@items_category_set_id", .Item(i)("items_category_set_id"))
                comm.Parameters.AddWithValue("@itcd", ItemsCategory_Header.itcd)
                comm.Parameters.AddWithValue("@itcatcd", config.IsNull(.Item(i)("itcatcd"), Nothing))
                comm.Parameters.AddWithValue("@itsubcatcd", config.IsNull(.Item(i)("itsubcatcd"), Nothing))
                comm.Parameters.AddWithValue("@itgroupcd", config.IsNull(.Item(i)("itgroupcd"), Nothing))
                comm.Parameters.AddWithValue("@itsubcd", config.IsNull(.Item(i)("itsubcd"), Nothing))
                comm.Parameters.AddWithValue("@items_sub_group2_id", config.IsNull(.Item(i)("items_sub_group2_id"), Nothing))  'Sitthana1 13/03/2018
                comm.Parameters.AddWithValue("@ittypecd", config.IsNull(.Item(i)("ittypecd"), Nothing))
                comm.Parameters.AddWithValue("@itsubcd2", config.IsNull(.Item(i)("itsubcd2"), Nothing))
                comm.Parameters.AddWithValue("@creation_date", ItemsCategory_Header.creation_date)
                comm.Parameters.AddWithValue("@created_by", ItemsCategory_Header.created_by)
                comm.Parameters.AddWithValue("@last_modified_date", ItemsCategory_Header.last_modified_date)
                comm.Parameters.AddWithValue("@last_modified_by", ItemsCategory_Header.last_modified_by)
                comm.Parameters.AddWithValue("@category_enabled", .Item(i)("category_enabled"))
                comm.Parameters.AddWithValue("@itnaturecd", ItemsCategory_Header.itnaturecd)
                comm.Parameters.AddWithValue("@empcd", clsuser.UserID)
                comm.CommandTimeout = 360
                '  comm.Parameters.AddWithValue("@checknew", CheckNEW)
            End With
            'Dim sql As String = config.BuildSQL(comm)
            Dim dac_int = New SqlDataAdapter(comm)
            Dim dtc_int = New DataTable
            Try
                dac_int.Fill(dtc_int)
            Catch ex As Exception
                ItemsCategory_Header.msgerr = ex.Message
                tran.Rollback()
                conn.Close()  'Sitthana 20190325
                Return False
            End Try
            Action = "ADD"
        Next

        comm.CommandText = "p_inventory_category_update_items_category"
        i = 0
        For i = 0 To dvItemsCategory_upd.Count - 1
            With dvItemsCategory_upd
                comm.Parameters.Clear()
                comm.Parameters.AddWithValue("@items_category_id", .Item(i)("items_category_id"))
                comm.Parameters.AddWithValue("@items_category_set_id", .Item(i)("items_category_set_id"))
                comm.Parameters.AddWithValue("@itcd", .Item(i)("itcd"))
                comm.Parameters.AddWithValue("@itcatcd", config.IsNull(.Item(i)("itcatcd"), Nothing))
                comm.Parameters.AddWithValue("@itsubcatcd", config.IsNull(.Item(i)("itsubcatcd"), Nothing))
                comm.Parameters.AddWithValue("@itgroupcd", config.IsNull(.Item(i)("itgroupcd"), Nothing))
                comm.Parameters.AddWithValue("@itsubcd", config.IsNull(.Item(i)("itsubcd"), Nothing))
                comm.Parameters.AddWithValue("@items_sub_group2_id", config.IsNull(.Item(i)("items_sub_group2_id"), Nothing))  'Sitthana 13/03/2018
                comm.Parameters.AddWithValue("@ittypecd", config.IsNull(.Item(i)("ittypecd"), Nothing))
                comm.Parameters.AddWithValue("@itsubcd2", config.IsNull(.Item(i)("itsubcd2"), Nothing))
                comm.Parameters.AddWithValue("@creation_date", config.IsNull(.Item(i)("creation_date"), ItemsCategory_Header.creation_date))
                comm.Parameters.AddWithValue("@created_by", config.IsNull(.Item(i)("created_by"), ItemsCategory_Header.created_by))
                comm.Parameters.AddWithValue("@last_modified_date", ItemsCategory_Header.last_modified_date)
                comm.Parameters.AddWithValue("@last_modified_by", ItemsCategory_Header.last_modified_by)
                comm.Parameters.AddWithValue("@category_enabled", .Item(i)("category_enabled"))
                comm.Parameters.AddWithValue("@itnaturecd", ItemsCategory_Header.itnaturecd)
                comm.Parameters.AddWithValue("@empcd", clsuser.UserID)
                comm.CommandTimeout = 360
                '  comm.Parameters.AddWithValue("@checknew", CheckNEW)
            End With
            'Dim sql As String = config.BuildSQL(comm)
            Dim dac_int = New SqlDataAdapter(comm)
            Dim dtc_int = New DataTable
            Try
                dac_int.Fill(dtc_int)
            Catch ex As Exception
                ItemsCategory_Header.msgerr = ex.Message
                tran.Rollback()
                conn.Close()  'Sitthana 20190325
                Return False
            End Try
            Action = "UPD"
        Next

        comm.CommandText = "p_inventory_category_delete_items_category"
        i = 0
        For i = 0 To dvItemsCategory_del.Count - 1
            With dvItemsCategory_del
                comm.Parameters.Clear()
                comm.Parameters.AddWithValue("@items_category_id", .Item(i)("items_category_id"))
                comm.Parameters.AddWithValue("@items_category_set_id", .Item(i)("items_category_set_id"))
                comm.Parameters.AddWithValue("@itcd", .Item(i)("itcd"))
                comm.Parameters.AddWithValue("@itcatcd", config.IsNull(.Item(i)("itcatcd"), Nothing))
                comm.Parameters.AddWithValue("@itsubcatcd", config.IsNull(.Item(i)("itsubcatcd"), Nothing))
                comm.Parameters.AddWithValue("@itgroupcd", config.IsNull(.Item(i)("itgroupcd"), Nothing))
                comm.Parameters.AddWithValue("@itsubcd", config.IsNull(.Item(i)("itsubcd"), Nothing))
                comm.Parameters.AddWithValue("@ittypecd", config.IsNull(.Item(i)("ittypecd"), Nothing))
                comm.Parameters.AddWithValue("@itsubcd2", config.IsNull(.Item(i)("itsubcd2"), Nothing))
                comm.Parameters.AddWithValue("@creation_date", .Item(i)("creation_date"))
                comm.Parameters.AddWithValue("@created_by", .Item(i)("created_by"))
                comm.Parameters.AddWithValue("@last_modified_date", ItemsCategory_Header.last_modified_date)
                comm.Parameters.AddWithValue("@last_modified_by", ItemsCategory_Header.last_modified_by)
                comm.Parameters.AddWithValue("@category_enabled", .Item(i)("category_enabled"))
                comm.Parameters.AddWithValue("@itnaturecd", ItemsCategory_Header.itnaturecd)
                comm.Parameters.AddWithValue("@empcd", clsuser.UserID)
                comm.CommandTimeout = 360
                '  comm.Parameters.AddWithValue("@checknew", CheckNEW)
            End With
            'Dim sql As String = config.BuildSQL(comm)
            Dim dac_int = New SqlDataAdapter(comm)
            Dim dtc_int = New DataTable
            Try
                dac_int.Fill(dtc_int)
            Catch ex As Exception
                ItemsCategory_Header.msgerr = ex.Message
                tran.Rollback()
                conn.Close()  'Sitthana 20190325
                Return False
            End Try
            Action = "DEL"
        Next

        comm.CommandText = "p_inventory_category_insert_items_properties"
        i = 0
        For i = 0 To dvItemsProperties_add.Count - 1
            With dvItemsProperties_add
                comm.Parameters.Clear()
                comm.Parameters.AddWithValue("@items_properties_id", ItemsProperties_Header.items_properties_id) '= 0
                comm.Parameters.AddWithValue("@itcd", ItemsProperties_Header.itcd)
                comm.Parameters.AddWithValue("@lookup_id", .Item(i)("lookup_id"))
                comm.Parameters.AddWithValue("@lookup_value_id", .Item(i)("lookup_value_id"))
                comm.Parameters.AddWithValue("@items_properties_enabled", .Item(i)("items_properties_enabled"))
                comm.Parameters.AddWithValue("@empcd", clsuser.UserID)
                comm.CommandTimeout = 360
            End With
            'Dim sql As String = config.BuildSQL(comm)
            Dim dac_int = New SqlDataAdapter(comm)
            Dim dtc_int = New DataTable
            Try
                dac_int.Fill(dtc_int)
            Catch ex As Exception
                ItemsCategory_Header.msgerr = ex.Message
                tran.Rollback()
                conn.Close()  'Sitthana 20190325
                Return False
            End Try
            Action = "ADD"
        Next

        comm.CommandText = "p_inventory_category_update_items_properties"
        i = 0
        For i = 0 To dvItemsProperties_upd.Count - 1
            With dvItemsProperties_upd
                comm.Parameters.Clear()
                comm.Parameters.AddWithValue("@items_properties_id", .Item(i)("items_properties_id"))
                comm.Parameters.AddWithValue("@itcd", .Item(i)("itcd"))
                comm.Parameters.AddWithValue("@lookup_id", .Item(i)("lookup_id"))
                comm.Parameters.AddWithValue("@lookup_value_id", .Item(i)("lookup_value_id"))
                comm.Parameters.AddWithValue("@items_properties_enabled", .Item(i)("items_properties_enabled"))
                comm.Parameters.AddWithValue("@empcd", clsuser.UserID)
                comm.CommandTimeout = 360
            End With
            'Dim sql As String = config.BuildSQL(comm)
            Dim dac_int = New SqlDataAdapter(comm)
            Dim dtc_int = New DataTable
            Try
                dac_int.Fill(dtc_int)
            Catch ex As Exception
                ItemsCategory_Header.msgerr = ex.Message
                tran.Rollback()
                conn.Close()  'Sitthana 20190325
                Return False
            End Try
            Action = "UPD"
        Next

        comm.CommandText = "p_inventory_category_delete_items_properties"
        i = 0
        For i = 0 To dvItemsProperties_del.Count - 1
            With dvItemsProperties_del
                comm.Parameters.Clear()
                comm.Parameters.AddWithValue("@items_properties_id", .Item(i)("items_properties_id"))
                comm.Parameters.AddWithValue("@itcd", .Item(i)("itcd"))
                comm.Parameters.AddWithValue("@lookup_id", .Item(i)("lookup_id"))
                comm.Parameters.AddWithValue("@lookup_value_id", .Item(i)("lookup_value_id"))
                comm.Parameters.AddWithValue("@items_properties_enabled", .Item(i)("items_properties_enabled"))
                comm.Parameters.AddWithValue("@empcd", clsuser.UserID)

                comm.CommandTimeout = 360
            End With
            'Dim sql As String = config.BuildSQL(comm)
            Dim dac_int = New SqlDataAdapter(comm)
            Dim dtc_int = New DataTable
            Try
                dac_int.Fill(dtc_int)
            Catch ex As Exception
                ItemsCategory_Header.msgerr = ex.Message
                tran.Rollback()
                conn.Close()  'Sitthana 20190325
                Return False
            End Try
            Action = "DEL"
        Next

        tran.Commit()
        conn.Close()  'Sitthana 20190325
        Return True
    End Function

    'Select data for report
    Public Function rep_designs_properties(pAppName As String, pSubappName As String, pSplFncName As String _
                                         , pCompo As String, pArticle As String, pCategory As String _
                                         , pSubcategory As String, pFabricGroup As String, pFabricSubgroup As String _
                                         , pDesignDateFrom As String, pDesignDateTo As String _
                                         , pFwthFrom As String, pFwthTo As String, pMtkgFrom As String, pMtkgTo As String
                                           ) As DataTable
        'Create By Sitthana 20200630
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "P_MASTER_PKG_rep_designs_properties"
        comm.Parameters.AddWithValue("@p_app_name", pAppName)
        comm.Parameters.AddWithValue("@p_subapp_name", pSubappName)
        comm.Parameters.AddWithValue("@p_spl_fnc_name", pSplFncName)
        comm.Parameters.AddWithValue("@p_compo", pCompo)
        comm.Parameters.AddWithValue("@p_article", pArticle)
        comm.Parameters.AddWithValue("@p_category", pCategory)
        comm.Parameters.AddWithValue("@p_subcategory", pSubcategory)
        comm.Parameters.AddWithValue("@p_fabric_group", pFabricGroup)
        comm.Parameters.AddWithValue("@p_fabric_subgroup", pFabricSubgroup)
        comm.Parameters.AddWithValue("@p_design_date_from", pDesignDateFrom)
        comm.Parameters.AddWithValue("@p_design_date_to", pDesignDateTo)
        comm.Parameters.AddWithValue("@p_fwth_from", pFwthFrom)
        comm.Parameters.AddWithValue("@p_fwth_to", pFwthTo)
        comm.Parameters.AddWithValue("@p_mtkg_from", pMtkgFrom)
        comm.Parameters.AddWithValue("@p_mtkg_to", pMtkgTo)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

    Public Function getLookupTypeId(pLookupType As String) As Integer
        Dim LookupType As Integer
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_lookup_select_lookup_type_id"
        comm.Parameters.AddWithValue("@p_lookup_type", pLookupType)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        If dt.Rows.Count > 0 Then
            LookupType = dt.Rows(0)("lookup_id")
        Else
            LookupType = -1
        End If
        conn.Close()
        Return LookupType
    End Function

    Public Function getLookupValueByType(ByRef pLookupId As Integer) As DataTable
        Dim conn As New SqlConnection((New classConnection).connection)
        Dim comm As New SqlCommand("", conn)
        comm.CommandType = CommandType.StoredProcedure
        comm.CommandText = "p_combo_lookup_value_by_value_type"
        comm.Parameters.AddWithValue("@lookup_id", pLookupId)
        Dim da As New SqlDataAdapter(comm)
        Dim dt As New DataTable
        da.Fill(dt)
        conn.Close()
        Return dt
    End Function

End Class
