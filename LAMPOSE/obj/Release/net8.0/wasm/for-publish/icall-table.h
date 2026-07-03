#define ICALL_TABLE_corlib 1

static int corlib_icall_indexes [] = {
218,
230,
231,
232,
233,
234,
235,
236,
237,
238,
241,
242,
243,
416,
417,
418,
447,
448,
449,
469,
470,
471,
472,
589,
590,
591,
594,
633,
634,
635,
638,
640,
642,
644,
649,
657,
658,
659,
660,
661,
662,
663,
664,
665,
666,
667,
668,
669,
670,
671,
672,
673,
675,
676,
677,
678,
679,
680,
681,
775,
776,
777,
778,
779,
780,
781,
782,
783,
784,
785,
786,
787,
788,
789,
790,
791,
793,
794,
795,
796,
797,
798,
799,
866,
867,
935,
942,
945,
947,
952,
953,
955,
956,
960,
961,
963,
965,
966,
969,
970,
971,
974,
976,
979,
981,
983,
992,
1059,
1061,
1063,
1073,
1074,
1075,
1076,
1078,
1085,
1086,
1087,
1088,
1089,
1097,
1098,
1099,
1103,
1104,
1106,
1110,
1111,
1112,
1396,
1586,
1587,
9600,
9601,
9603,
9604,
9605,
9606,
9607,
9609,
9611,
9613,
9614,
9625,
9627,
9632,
9634,
9636,
9638,
9689,
9690,
9692,
9693,
9694,
9695,
9696,
9698,
9700,
10795,
10799,
10801,
10802,
10803,
10804,
11065,
11066,
11067,
11068,
11086,
11087,
11088,
11090,
11133,
11203,
11205,
11207,
11216,
11217,
11218,
11219,
11220,
11670,
11671,
11676,
11677,
11711,
11731,
11738,
11745,
11756,
11760,
11785,
11865,
11867,
11878,
11880,
11881,
11882,
11889,
11903,
11923,
11924,
11932,
11934,
11941,
11942,
11945,
11947,
11952,
11958,
11959,
11966,
11968,
11980,
11983,
11984,
11985,
11996,
12005,
12011,
12012,
12013,
12015,
12016,
12033,
12035,
12049,
12070,
12071,
12096,
12101,
12131,
12132,
12674,
12688,
12783,
12784,
12999,
13000,
13007,
13008,
13009,
13015,
13112,
13613,
13614,
14064,
14065,
14070,
14080,
15036,
15057,
15059,
15061,
};
void ves_icall_System_Array_InternalCreate (int,int,int,int,int);
int ves_icall_System_Array_GetCorElementTypeOfElementTypeInternal (int);
int ves_icall_System_Array_IsValueOfElementTypeInternal (int,int);
int ves_icall_System_Array_CanChangePrimitive (int,int,int);
int ves_icall_System_Array_FastCopy (int,int,int,int,int);
int ves_icall_System_Array_GetLengthInternal_raw (int,int,int);
int ves_icall_System_Array_GetLowerBoundInternal_raw (int,int,int);
void ves_icall_System_Array_GetGenericValue_icall (int,int,int);
void ves_icall_System_Array_GetValueImpl_raw (int,int,int,int);
void ves_icall_System_Array_SetGenericValue_icall (int,int,int);
void ves_icall_System_Array_SetValueImpl_raw (int,int,int,int);
void ves_icall_System_Array_InitializeInternal_raw (int,int);
void ves_icall_System_Array_SetValueRelaxedImpl_raw (int,int,int,int);
void ves_icall_System_Runtime_RuntimeImports_ZeroMemory (int,int);
void ves_icall_System_Runtime_RuntimeImports_Memmove (int,int,int);
void ves_icall_System_Buffer_BulkMoveWithWriteBarrier (int,int,int,int);
int ves_icall_System_Delegate_AllocDelegateLike_internal_raw (int,int);
int ves_icall_System_Delegate_CreateDelegate_internal_raw (int,int,int,int,int);
int ves_icall_System_Delegate_GetVirtualMethod_internal_raw (int,int);
void ves_icall_System_Enum_GetEnumValuesAndNames_raw (int,int,int,int);
void ves_icall_System_Enum_InternalBoxEnum_raw (int,int,int64_t,int);
int ves_icall_System_Enum_InternalGetCorElementType (int);
void ves_icall_System_Enum_InternalGetUnderlyingType_raw (int,int,int);
int ves_icall_System_Environment_get_ProcessorCount ();
int ves_icall_System_Environment_get_TickCount ();
int64_t ves_icall_System_Environment_get_TickCount64 ();
void ves_icall_System_Environment_FailFast_raw (int,int,int,int);
int ves_icall_System_GC_GetCollectionCount (int);
void ves_icall_System_GC_register_ephemeron_array_raw (int,int);
int ves_icall_System_GC_get_ephemeron_tombstone_raw (int);
void ves_icall_System_GC_SuppressFinalize_raw (int,int);
void ves_icall_System_GC_ReRegisterForFinalize_raw (int,int);
void ves_icall_System_GC_GetGCMemoryInfo (int,int,int,int,int,int);
int ves_icall_System_GC_AllocPinnedArray_raw (int,int,int);
int ves_icall_System_Object_MemberwiseClone_raw (int,int);
double ves_icall_System_Math_Acos (double);
double ves_icall_System_Math_Acosh (double);
double ves_icall_System_Math_Asin (double);
double ves_icall_System_Math_Asinh (double);
double ves_icall_System_Math_Atan (double);
double ves_icall_System_Math_Atan2 (double,double);
double ves_icall_System_Math_Atanh (double);
double ves_icall_System_Math_Cbrt (double);
double ves_icall_System_Math_Ceiling (double);
double ves_icall_System_Math_Cos (double);
double ves_icall_System_Math_Cosh (double);
double ves_icall_System_Math_Exp (double);
double ves_icall_System_Math_Floor (double);
double ves_icall_System_Math_Log (double);
double ves_icall_System_Math_Log10 (double);
double ves_icall_System_Math_Pow (double,double);
double ves_icall_System_Math_Sin (double);
double ves_icall_System_Math_Sinh (double);
double ves_icall_System_Math_Sqrt (double);
double ves_icall_System_Math_Tan (double);
double ves_icall_System_Math_Tanh (double);
double ves_icall_System_Math_FusedMultiplyAdd (double,double,double);
double ves_icall_System_Math_Log2 (double);
double ves_icall_System_Math_ModF (double,int);
float ves_icall_System_MathF_Acos (float);
float ves_icall_System_MathF_Acosh (float);
float ves_icall_System_MathF_Asin (float);
float ves_icall_System_MathF_Asinh (float);
float ves_icall_System_MathF_Atan (float);
float ves_icall_System_MathF_Atan2 (float,float);
float ves_icall_System_MathF_Atanh (float);
float ves_icall_System_MathF_Cbrt (float);
float ves_icall_System_MathF_Ceiling (float);
float ves_icall_System_MathF_Cos (float);
float ves_icall_System_MathF_Cosh (float);
float ves_icall_System_MathF_Exp (float);
float ves_icall_System_MathF_Floor (float);
float ves_icall_System_MathF_Log (float);
float ves_icall_System_MathF_Log10 (float);
float ves_icall_System_MathF_Pow (float,float);
float ves_icall_System_MathF_Sin (float);
float ves_icall_System_MathF_Sinh (float);
float ves_icall_System_MathF_Sqrt (float);
float ves_icall_System_MathF_Tan (float);
float ves_icall_System_MathF_Tanh (float);
float ves_icall_System_MathF_FusedMultiplyAdd (float,float,float);
float ves_icall_System_MathF_Log2 (float);
float ves_icall_System_MathF_ModF (float,int);
void ves_icall_RuntimeMethodHandle_ReboxFromNullable_raw (int,int,int);
void ves_icall_RuntimeMethodHandle_ReboxToNullable_raw (int,int,int,int);
int ves_icall_RuntimeType_GetCorrespondingInflatedMethod_raw (int,int,int);
void ves_icall_RuntimeType_make_array_type_raw (int,int,int,int);
void ves_icall_RuntimeType_make_byref_type_raw (int,int,int);
void ves_icall_RuntimeType_make_pointer_type_raw (int,int,int);
void ves_icall_RuntimeType_MakeGenericType_raw (int,int,int,int);
int ves_icall_RuntimeType_GetMethodsByName_native_raw (int,int,int,int,int);
int ves_icall_RuntimeType_GetPropertiesByName_native_raw (int,int,int,int,int);
int ves_icall_RuntimeType_GetConstructors_native_raw (int,int,int);
int ves_icall_System_RuntimeType_CreateInstanceInternal_raw (int,int);
void ves_icall_System_RuntimeType_AllocateValueType_raw (int,int,int,int);
void ves_icall_RuntimeType_GetDeclaringMethod_raw (int,int,int);
void ves_icall_System_RuntimeType_getFullName_raw (int,int,int,int,int);
void ves_icall_RuntimeType_GetGenericArgumentsInternal_raw (int,int,int,int);
int ves_icall_RuntimeType_GetGenericParameterPosition (int);
int ves_icall_RuntimeType_GetEvents_native_raw (int,int,int,int);
int ves_icall_RuntimeType_GetFields_native_raw (int,int,int,int,int);
void ves_icall_RuntimeType_GetInterfaces_raw (int,int,int);
int ves_icall_RuntimeType_GetNestedTypes_native_raw (int,int,int,int,int);
void ves_icall_RuntimeType_GetDeclaringType_raw (int,int,int);
void ves_icall_RuntimeType_GetName_raw (int,int,int);
void ves_icall_RuntimeType_GetNamespace_raw (int,int,int);
int ves_icall_RuntimeType_FunctionPointerReturnAndParameterTypes_raw (int,int);
int ves_icall_RuntimeTypeHandle_GetAttributes (int);
int ves_icall_RuntimeTypeHandle_GetMetadataToken_raw (int,int);
void ves_icall_RuntimeTypeHandle_GetGenericTypeDefinition_impl_raw (int,int,int);
int ves_icall_RuntimeTypeHandle_GetCorElementType (int);
int ves_icall_RuntimeTypeHandle_HasInstantiation (int);
int ves_icall_RuntimeTypeHandle_IsComObject_raw (int,int);
int ves_icall_RuntimeTypeHandle_IsInstanceOfType_raw (int,int,int);
int ves_icall_RuntimeTypeHandle_HasReferences_raw (int,int);
int ves_icall_RuntimeTypeHandle_GetArrayRank_raw (int,int);
void ves_icall_RuntimeTypeHandle_GetAssembly_raw (int,int,int);
void ves_icall_RuntimeTypeHandle_GetElementType_raw (int,int,int);
void ves_icall_RuntimeTypeHandle_GetModule_raw (int,int,int);
void ves_icall_RuntimeTypeHandle_GetBaseType_raw (int,int,int);
int ves_icall_RuntimeTypeHandle_type_is_assignable_from_raw (int,int,int);
int ves_icall_RuntimeTypeHandle_IsGenericTypeDefinition (int);
int ves_icall_RuntimeTypeHandle_GetGenericParameterInfo_raw (int,int);
int ves_icall_RuntimeTypeHandle_is_subclass_of_raw (int,int,int);
int ves_icall_RuntimeTypeHandle_IsByRefLike_raw (int,int);
void ves_icall_System_RuntimeTypeHandle_internal_from_name_raw (int,int,int,int,int,int);
int ves_icall_System_String_FastAllocateString_raw (int,int);
int ves_icall_System_String_InternalIsInterned_raw (int,int);
int ves_icall_System_String_InternalIntern_raw (int,int);
int ves_icall_System_Type_internal_from_handle_raw (int,int);
int ves_icall_System_ValueType_InternalGetHashCode_raw (int,int,int);
int ves_icall_System_ValueType_Equals_raw (int,int,int,int);
int ves_icall_System_Threading_Interlocked_CompareExchange_Int (int,int,int);
void ves_icall_System_Threading_Interlocked_CompareExchange_Object (int,int,int,int);
int ves_icall_System_Threading_Interlocked_Decrement_Int (int);
int ves_icall_System_Threading_Interlocked_Increment_Int (int);
int64_t ves_icall_System_Threading_Interlocked_Increment_Long (int);
int ves_icall_System_Threading_Interlocked_Exchange_Int (int,int);
void ves_icall_System_Threading_Interlocked_Exchange_Object (int,int,int);
int64_t ves_icall_System_Threading_Interlocked_CompareExchange_Long (int,int64_t,int64_t);
int64_t ves_icall_System_Threading_Interlocked_Exchange_Long (int,int64_t);
int ves_icall_System_Threading_Interlocked_Add_Int (int,int);
int64_t ves_icall_System_Threading_Interlocked_Add_Long (int,int64_t);
void ves_icall_System_Threading_Monitor_Monitor_Enter_raw (int,int);
void mono_monitor_exit_icall_raw (int,int);
void ves_icall_System_Threading_Monitor_Monitor_pulse_raw (int,int);
void ves_icall_System_Threading_Monitor_Monitor_pulse_all_raw (int,int);
int ves_icall_System_Threading_Monitor_Monitor_wait_raw (int,int,int,int);
void ves_icall_System_Threading_Monitor_Monitor_try_enter_with_atomic_var_raw (int,int,int,int,int);
void ves_icall_System_Threading_Thread_InitInternal_raw (int,int);
int ves_icall_System_Threading_Thread_GetCurrentThread ();
void ves_icall_System_Threading_InternalThread_Thread_free_internal_raw (int,int);
int ves_icall_System_Threading_Thread_GetState_raw (int,int);
void ves_icall_System_Threading_Thread_SetState_raw (int,int,int);
void ves_icall_System_Threading_Thread_ClrState_raw (int,int,int);
void ves_icall_System_Threading_Thread_SetName_icall_raw (int,int,int,int);
int ves_icall_System_Threading_Thread_YieldInternal ();
void ves_icall_System_Threading_Thread_SetPriority_raw (int,int,int);
void ves_icall_System_Runtime_Loader_AssemblyLoadContext_PrepareForAssemblyLoadContextRelease_raw (int,int,int);
int ves_icall_System_Runtime_Loader_AssemblyLoadContext_GetLoadContextForAssembly_raw (int,int);
int ves_icall_System_Runtime_Loader_AssemblyLoadContext_InternalLoadFile_raw (int,int,int,int);
int ves_icall_System_Runtime_Loader_AssemblyLoadContext_InternalInitializeNativeALC_raw (int,int,int,int,int);
int ves_icall_System_Runtime_Loader_AssemblyLoadContext_InternalLoadFromStream_raw (int,int,int,int,int,int);
int ves_icall_System_Runtime_Loader_AssemblyLoadContext_InternalGetLoadedAssemblies_raw (int);
int ves_icall_System_GCHandle_InternalAlloc_raw (int,int,int);
void ves_icall_System_GCHandle_InternalFree_raw (int,int);
int ves_icall_System_GCHandle_InternalGet_raw (int,int);
void ves_icall_System_GCHandle_InternalSet_raw (int,int,int);
int ves_icall_System_Runtime_InteropServices_Marshal_GetLastPInvokeError ();
void ves_icall_System_Runtime_InteropServices_Marshal_SetLastPInvokeError (int);
void ves_icall_System_Runtime_InteropServices_Marshal_StructureToPtr_raw (int,int,int,int);
int ves_icall_System_Runtime_InteropServices_Marshal_SizeOfHelper_raw (int,int,int);
int ves_icall_System_Runtime_InteropServices_NativeLibrary_LoadByName_raw (int,int,int,int,int,int);
int ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_InternalGetHashCode_raw (int,int);
int ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_InternalTryGetHashCode_raw (int,int);
int ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_GetObjectValue_raw (int,int);
int ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_GetUninitializedObjectInternal_raw (int,int);
void ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_InitializeArray_raw (int,int,int);
int ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_GetSpanDataFrom_raw (int,int,int,int);
void ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_RunClassConstructor_raw (int,int);
int ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_SufficientExecutionStack ();
int ves_icall_System_Reflection_Assembly_GetExecutingAssembly_raw (int,int);
int ves_icall_System_Reflection_Assembly_GetEntryAssembly_raw (int);
int ves_icall_System_Reflection_Assembly_InternalLoad_raw (int,int,int,int);
int ves_icall_System_Reflection_Assembly_InternalGetType_raw (int,int,int,int,int,int);
int ves_icall_System_Reflection_AssemblyName_GetNativeName (int);
int ves_icall_MonoCustomAttrs_GetCustomAttributesInternal_raw (int,int,int,int);
int ves_icall_MonoCustomAttrs_GetCustomAttributesDataInternal_raw (int,int);
int ves_icall_MonoCustomAttrs_IsDefinedInternal_raw (int,int,int);
int ves_icall_System_Reflection_FieldInfo_internal_from_handle_type_raw (int,int,int);
int ves_icall_System_Reflection_FieldInfo_get_marshal_info_raw (int,int);
int ves_icall_System_Reflection_LoaderAllocatorScout_Destroy (int);
void ves_icall_System_Reflection_RuntimeAssembly_GetManifestResourceNames_raw (int,int,int);
void ves_icall_System_Reflection_RuntimeAssembly_GetExportedTypes_raw (int,int,int);
void ves_icall_System_Reflection_RuntimeAssembly_GetInfo_raw (int,int,int,int);
int ves_icall_System_Reflection_RuntimeAssembly_GetManifestResourceInternal_raw (int,int,int,int,int);
void ves_icall_System_Reflection_Assembly_GetManifestModuleInternal_raw (int,int,int);
void ves_icall_System_Reflection_RuntimeAssembly_GetModulesInternal_raw (int,int,int);
void ves_icall_System_Reflection_RuntimeCustomAttributeData_ResolveArgumentsInternal_raw (int,int,int,int,int,int,int);
void ves_icall_RuntimeEventInfo_get_event_info_raw (int,int,int);
int ves_icall_reflection_get_token_raw (int,int);
int ves_icall_System_Reflection_EventInfo_internal_from_handle_type_raw (int,int,int);
int ves_icall_RuntimeFieldInfo_ResolveType_raw (int,int);
int ves_icall_RuntimeFieldInfo_GetParentType_raw (int,int,int);
int ves_icall_RuntimeFieldInfo_GetFieldOffset_raw (int,int);
int ves_icall_RuntimeFieldInfo_GetValueInternal_raw (int,int,int);
void ves_icall_RuntimeFieldInfo_SetValueInternal_raw (int,int,int,int);
int ves_icall_RuntimeFieldInfo_GetRawConstantValue_raw (int,int);
int ves_icall_reflection_get_token_raw (int,int);
void ves_icall_get_method_info_raw (int,int,int);
int ves_icall_get_method_attributes (int);
int ves_icall_System_Reflection_MonoMethodInfo_get_parameter_info_raw (int,int,int);
int ves_icall_System_MonoMethodInfo_get_retval_marshal_raw (int,int);
int ves_icall_System_Reflection_RuntimeMethodInfo_GetMethodFromHandleInternalType_native_raw (int,int,int,int);
int ves_icall_RuntimeMethodInfo_get_name_raw (int,int);
int ves_icall_RuntimeMethodInfo_get_base_method_raw (int,int,int);
int ves_icall_reflection_get_token_raw (int,int);
int ves_icall_InternalInvoke_raw (int,int,int,int,int);
void ves_icall_RuntimeMethodInfo_GetPInvoke_raw (int,int,int,int,int);
int ves_icall_RuntimeMethodInfo_MakeGenericMethod_impl_raw (int,int,int);
int ves_icall_RuntimeMethodInfo_GetGenericArguments_raw (int,int);
int ves_icall_RuntimeMethodInfo_GetGenericMethodDefinition_raw (int,int);
int ves_icall_RuntimeMethodInfo_get_IsGenericMethodDefinition_raw (int,int);
int ves_icall_RuntimeMethodInfo_get_IsGenericMethod_raw (int,int);
void ves_icall_InvokeClassConstructor_raw (int,int);
int ves_icall_InternalInvoke_raw (int,int,int,int,int);
int ves_icall_reflection_get_token_raw (int,int);
void ves_icall_System_Reflection_RuntimeModule_GetGuidInternal_raw (int,int,int);
int ves_icall_System_Reflection_RuntimeModule_ResolveMethodToken_raw (int,int,int,int,int,int);
int ves_icall_RuntimeParameterInfo_GetTypeModifiers_raw (int,int,int,int,int,int);
void ves_icall_RuntimePropertyInfo_get_property_info_raw (int,int,int,int);
int ves_icall_reflection_get_token_raw (int,int);
int ves_icall_System_Reflection_RuntimePropertyInfo_internal_from_handle_type_raw (int,int,int);
int ves_icall_CustomAttributeBuilder_GetBlob_raw (int,int,int,int,int,int,int,int);
void ves_icall_DynamicMethod_create_dynamic_method_raw (int,int,int,int,int);
void ves_icall_AssemblyBuilder_basic_init_raw (int,int);
void ves_icall_AssemblyBuilder_UpdateNativeCustomAttributes_raw (int,int);
void ves_icall_ModuleBuilder_basic_init_raw (int,int);
void ves_icall_ModuleBuilder_set_wrappers_type_raw (int,int,int);
int ves_icall_ModuleBuilder_getUSIndex_raw (int,int,int);
int ves_icall_ModuleBuilder_getToken_raw (int,int,int,int);
int ves_icall_ModuleBuilder_getMethodToken_raw (int,int,int,int);
void ves_icall_ModuleBuilder_RegisterToken_raw (int,int,int,int);
int ves_icall_TypeBuilder_create_runtime_class_raw (int,int);
int ves_icall_System_IO_Stream_HasOverriddenBeginEndRead_raw (int,int);
int ves_icall_System_IO_Stream_HasOverriddenBeginEndWrite_raw (int,int);
int ves_icall_System_Diagnostics_Debugger_IsLogging ();
void ves_icall_System_Diagnostics_Debugger_Log (int,int,int);
int ves_icall_System_Diagnostics_StackFrame_GetFrameInfo (int,int,int,int,int,int,int,int);
void ves_icall_System_Diagnostics_StackTrace_GetTrace (int,int,int,int);
int ves_icall_Mono_RuntimeClassHandle_GetTypeFromClass (int);
void ves_icall_Mono_RuntimeGPtrArrayHandle_GPtrArrayFree (int);
int ves_icall_Mono_SafeStringMarshal_StringToUtf8 (int);
void ves_icall_Mono_SafeStringMarshal_GFree (int);
static void *corlib_icall_funcs [] = {
// token 218,
ves_icall_System_Array_InternalCreate,
// token 230,
ves_icall_System_Array_GetCorElementTypeOfElementTypeInternal,
// token 231,
ves_icall_System_Array_IsValueOfElementTypeInternal,
// token 232,
ves_icall_System_Array_CanChangePrimitive,
// token 233,
ves_icall_System_Array_FastCopy,
// token 234,
ves_icall_System_Array_GetLengthInternal_raw,
// token 235,
ves_icall_System_Array_GetLowerBoundInternal_raw,
// token 236,
ves_icall_System_Array_GetGenericValue_icall,
// token 237,
ves_icall_System_Array_GetValueImpl_raw,
// token 238,
ves_icall_System_Array_SetGenericValue_icall,
// token 241,
ves_icall_System_Array_SetValueImpl_raw,
// token 242,
ves_icall_System_Array_InitializeInternal_raw,
// token 243,
ves_icall_System_Array_SetValueRelaxedImpl_raw,
// token 416,
ves_icall_System_Runtime_RuntimeImports_ZeroMemory,
// token 417,
ves_icall_System_Runtime_RuntimeImports_Memmove,
// token 418,
ves_icall_System_Buffer_BulkMoveWithWriteBarrier,
// token 447,
ves_icall_System_Delegate_AllocDelegateLike_internal_raw,
// token 448,
ves_icall_System_Delegate_CreateDelegate_internal_raw,
// token 449,
ves_icall_System_Delegate_GetVirtualMethod_internal_raw,
// token 469,
ves_icall_System_Enum_GetEnumValuesAndNames_raw,
// token 470,
ves_icall_System_Enum_InternalBoxEnum_raw,
// token 471,
ves_icall_System_Enum_InternalGetCorElementType,
// token 472,
ves_icall_System_Enum_InternalGetUnderlyingType_raw,
// token 589,
ves_icall_System_Environment_get_ProcessorCount,
// token 590,
ves_icall_System_Environment_get_TickCount,
// token 591,
ves_icall_System_Environment_get_TickCount64,
// token 594,
ves_icall_System_Environment_FailFast_raw,
// token 633,
ves_icall_System_GC_GetCollectionCount,
// token 634,
ves_icall_System_GC_register_ephemeron_array_raw,
// token 635,
ves_icall_System_GC_get_ephemeron_tombstone_raw,
// token 638,
ves_icall_System_GC_SuppressFinalize_raw,
// token 640,
ves_icall_System_GC_ReRegisterForFinalize_raw,
// token 642,
ves_icall_System_GC_GetGCMemoryInfo,
// token 644,
ves_icall_System_GC_AllocPinnedArray_raw,
// token 649,
ves_icall_System_Object_MemberwiseClone_raw,
// token 657,
ves_icall_System_Math_Acos,
// token 658,
ves_icall_System_Math_Acosh,
// token 659,
ves_icall_System_Math_Asin,
// token 660,
ves_icall_System_Math_Asinh,
// token 661,
ves_icall_System_Math_Atan,
// token 662,
ves_icall_System_Math_Atan2,
// token 663,
ves_icall_System_Math_Atanh,
// token 664,
ves_icall_System_Math_Cbrt,
// token 665,
ves_icall_System_Math_Ceiling,
// token 666,
ves_icall_System_Math_Cos,
// token 667,
ves_icall_System_Math_Cosh,
// token 668,
ves_icall_System_Math_Exp,
// token 669,
ves_icall_System_Math_Floor,
// token 670,
ves_icall_System_Math_Log,
// token 671,
ves_icall_System_Math_Log10,
// token 672,
ves_icall_System_Math_Pow,
// token 673,
ves_icall_System_Math_Sin,
// token 675,
ves_icall_System_Math_Sinh,
// token 676,
ves_icall_System_Math_Sqrt,
// token 677,
ves_icall_System_Math_Tan,
// token 678,
ves_icall_System_Math_Tanh,
// token 679,
ves_icall_System_Math_FusedMultiplyAdd,
// token 680,
ves_icall_System_Math_Log2,
// token 681,
ves_icall_System_Math_ModF,
// token 775,
ves_icall_System_MathF_Acos,
// token 776,
ves_icall_System_MathF_Acosh,
// token 777,
ves_icall_System_MathF_Asin,
// token 778,
ves_icall_System_MathF_Asinh,
// token 779,
ves_icall_System_MathF_Atan,
// token 780,
ves_icall_System_MathF_Atan2,
// token 781,
ves_icall_System_MathF_Atanh,
// token 782,
ves_icall_System_MathF_Cbrt,
// token 783,
ves_icall_System_MathF_Ceiling,
// token 784,
ves_icall_System_MathF_Cos,
// token 785,
ves_icall_System_MathF_Cosh,
// token 786,
ves_icall_System_MathF_Exp,
// token 787,
ves_icall_System_MathF_Floor,
// token 788,
ves_icall_System_MathF_Log,
// token 789,
ves_icall_System_MathF_Log10,
// token 790,
ves_icall_System_MathF_Pow,
// token 791,
ves_icall_System_MathF_Sin,
// token 793,
ves_icall_System_MathF_Sinh,
// token 794,
ves_icall_System_MathF_Sqrt,
// token 795,
ves_icall_System_MathF_Tan,
// token 796,
ves_icall_System_MathF_Tanh,
// token 797,
ves_icall_System_MathF_FusedMultiplyAdd,
// token 798,
ves_icall_System_MathF_Log2,
// token 799,
ves_icall_System_MathF_ModF,
// token 866,
ves_icall_RuntimeMethodHandle_ReboxFromNullable_raw,
// token 867,
ves_icall_RuntimeMethodHandle_ReboxToNullable_raw,
// token 935,
ves_icall_RuntimeType_GetCorrespondingInflatedMethod_raw,
// token 942,
ves_icall_RuntimeType_make_array_type_raw,
// token 945,
ves_icall_RuntimeType_make_byref_type_raw,
// token 947,
ves_icall_RuntimeType_make_pointer_type_raw,
// token 952,
ves_icall_RuntimeType_MakeGenericType_raw,
// token 953,
ves_icall_RuntimeType_GetMethodsByName_native_raw,
// token 955,
ves_icall_RuntimeType_GetPropertiesByName_native_raw,
// token 956,
ves_icall_RuntimeType_GetConstructors_native_raw,
// token 960,
ves_icall_System_RuntimeType_CreateInstanceInternal_raw,
// token 961,
ves_icall_System_RuntimeType_AllocateValueType_raw,
// token 963,
ves_icall_RuntimeType_GetDeclaringMethod_raw,
// token 965,
ves_icall_System_RuntimeType_getFullName_raw,
// token 966,
ves_icall_RuntimeType_GetGenericArgumentsInternal_raw,
// token 969,
ves_icall_RuntimeType_GetGenericParameterPosition,
// token 970,
ves_icall_RuntimeType_GetEvents_native_raw,
// token 971,
ves_icall_RuntimeType_GetFields_native_raw,
// token 974,
ves_icall_RuntimeType_GetInterfaces_raw,
// token 976,
ves_icall_RuntimeType_GetNestedTypes_native_raw,
// token 979,
ves_icall_RuntimeType_GetDeclaringType_raw,
// token 981,
ves_icall_RuntimeType_GetName_raw,
// token 983,
ves_icall_RuntimeType_GetNamespace_raw,
// token 992,
ves_icall_RuntimeType_FunctionPointerReturnAndParameterTypes_raw,
// token 1059,
ves_icall_RuntimeTypeHandle_GetAttributes,
// token 1061,
ves_icall_RuntimeTypeHandle_GetMetadataToken_raw,
// token 1063,
ves_icall_RuntimeTypeHandle_GetGenericTypeDefinition_impl_raw,
// token 1073,
ves_icall_RuntimeTypeHandle_GetCorElementType,
// token 1074,
ves_icall_RuntimeTypeHandle_HasInstantiation,
// token 1075,
ves_icall_RuntimeTypeHandle_IsComObject_raw,
// token 1076,
ves_icall_RuntimeTypeHandle_IsInstanceOfType_raw,
// token 1078,
ves_icall_RuntimeTypeHandle_HasReferences_raw,
// token 1085,
ves_icall_RuntimeTypeHandle_GetArrayRank_raw,
// token 1086,
ves_icall_RuntimeTypeHandle_GetAssembly_raw,
// token 1087,
ves_icall_RuntimeTypeHandle_GetElementType_raw,
// token 1088,
ves_icall_RuntimeTypeHandle_GetModule_raw,
// token 1089,
ves_icall_RuntimeTypeHandle_GetBaseType_raw,
// token 1097,
ves_icall_RuntimeTypeHandle_type_is_assignable_from_raw,
// token 1098,
ves_icall_RuntimeTypeHandle_IsGenericTypeDefinition,
// token 1099,
ves_icall_RuntimeTypeHandle_GetGenericParameterInfo_raw,
// token 1103,
ves_icall_RuntimeTypeHandle_is_subclass_of_raw,
// token 1104,
ves_icall_RuntimeTypeHandle_IsByRefLike_raw,
// token 1106,
ves_icall_System_RuntimeTypeHandle_internal_from_name_raw,
// token 1110,
ves_icall_System_String_FastAllocateString_raw,
// token 1111,
ves_icall_System_String_InternalIsInterned_raw,
// token 1112,
ves_icall_System_String_InternalIntern_raw,
// token 1396,
ves_icall_System_Type_internal_from_handle_raw,
// token 1586,
ves_icall_System_ValueType_InternalGetHashCode_raw,
// token 1587,
ves_icall_System_ValueType_Equals_raw,
// token 9600,
ves_icall_System_Threading_Interlocked_CompareExchange_Int,
// token 9601,
ves_icall_System_Threading_Interlocked_CompareExchange_Object,
// token 9603,
ves_icall_System_Threading_Interlocked_Decrement_Int,
// token 9604,
ves_icall_System_Threading_Interlocked_Increment_Int,
// token 9605,
ves_icall_System_Threading_Interlocked_Increment_Long,
// token 9606,
ves_icall_System_Threading_Interlocked_Exchange_Int,
// token 9607,
ves_icall_System_Threading_Interlocked_Exchange_Object,
// token 9609,
ves_icall_System_Threading_Interlocked_CompareExchange_Long,
// token 9611,
ves_icall_System_Threading_Interlocked_Exchange_Long,
// token 9613,
ves_icall_System_Threading_Interlocked_Add_Int,
// token 9614,
ves_icall_System_Threading_Interlocked_Add_Long,
// token 9625,
ves_icall_System_Threading_Monitor_Monitor_Enter_raw,
// token 9627,
mono_monitor_exit_icall_raw,
// token 9632,
ves_icall_System_Threading_Monitor_Monitor_pulse_raw,
// token 9634,
ves_icall_System_Threading_Monitor_Monitor_pulse_all_raw,
// token 9636,
ves_icall_System_Threading_Monitor_Monitor_wait_raw,
// token 9638,
ves_icall_System_Threading_Monitor_Monitor_try_enter_with_atomic_var_raw,
// token 9689,
ves_icall_System_Threading_Thread_InitInternal_raw,
// token 9690,
ves_icall_System_Threading_Thread_GetCurrentThread,
// token 9692,
ves_icall_System_Threading_InternalThread_Thread_free_internal_raw,
// token 9693,
ves_icall_System_Threading_Thread_GetState_raw,
// token 9694,
ves_icall_System_Threading_Thread_SetState_raw,
// token 9695,
ves_icall_System_Threading_Thread_ClrState_raw,
// token 9696,
ves_icall_System_Threading_Thread_SetName_icall_raw,
// token 9698,
ves_icall_System_Threading_Thread_YieldInternal,
// token 9700,
ves_icall_System_Threading_Thread_SetPriority_raw,
// token 10795,
ves_icall_System_Runtime_Loader_AssemblyLoadContext_PrepareForAssemblyLoadContextRelease_raw,
// token 10799,
ves_icall_System_Runtime_Loader_AssemblyLoadContext_GetLoadContextForAssembly_raw,
// token 10801,
ves_icall_System_Runtime_Loader_AssemblyLoadContext_InternalLoadFile_raw,
// token 10802,
ves_icall_System_Runtime_Loader_AssemblyLoadContext_InternalInitializeNativeALC_raw,
// token 10803,
ves_icall_System_Runtime_Loader_AssemblyLoadContext_InternalLoadFromStream_raw,
// token 10804,
ves_icall_System_Runtime_Loader_AssemblyLoadContext_InternalGetLoadedAssemblies_raw,
// token 11065,
ves_icall_System_GCHandle_InternalAlloc_raw,
// token 11066,
ves_icall_System_GCHandle_InternalFree_raw,
// token 11067,
ves_icall_System_GCHandle_InternalGet_raw,
// token 11068,
ves_icall_System_GCHandle_InternalSet_raw,
// token 11086,
ves_icall_System_Runtime_InteropServices_Marshal_GetLastPInvokeError,
// token 11087,
ves_icall_System_Runtime_InteropServices_Marshal_SetLastPInvokeError,
// token 11088,
ves_icall_System_Runtime_InteropServices_Marshal_StructureToPtr_raw,
// token 11090,
ves_icall_System_Runtime_InteropServices_Marshal_SizeOfHelper_raw,
// token 11133,
ves_icall_System_Runtime_InteropServices_NativeLibrary_LoadByName_raw,
// token 11203,
ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_InternalGetHashCode_raw,
// token 11205,
ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_InternalTryGetHashCode_raw,
// token 11207,
ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_GetObjectValue_raw,
// token 11216,
ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_GetUninitializedObjectInternal_raw,
// token 11217,
ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_InitializeArray_raw,
// token 11218,
ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_GetSpanDataFrom_raw,
// token 11219,
ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_RunClassConstructor_raw,
// token 11220,
ves_icall_System_Runtime_CompilerServices_RuntimeHelpers_SufficientExecutionStack,
// token 11670,
ves_icall_System_Reflection_Assembly_GetExecutingAssembly_raw,
// token 11671,
ves_icall_System_Reflection_Assembly_GetEntryAssembly_raw,
// token 11676,
ves_icall_System_Reflection_Assembly_InternalLoad_raw,
// token 11677,
ves_icall_System_Reflection_Assembly_InternalGetType_raw,
// token 11711,
ves_icall_System_Reflection_AssemblyName_GetNativeName,
// token 11731,
ves_icall_MonoCustomAttrs_GetCustomAttributesInternal_raw,
// token 11738,
ves_icall_MonoCustomAttrs_GetCustomAttributesDataInternal_raw,
// token 11745,
ves_icall_MonoCustomAttrs_IsDefinedInternal_raw,
// token 11756,
ves_icall_System_Reflection_FieldInfo_internal_from_handle_type_raw,
// token 11760,
ves_icall_System_Reflection_FieldInfo_get_marshal_info_raw,
// token 11785,
ves_icall_System_Reflection_LoaderAllocatorScout_Destroy,
// token 11865,
ves_icall_System_Reflection_RuntimeAssembly_GetManifestResourceNames_raw,
// token 11867,
ves_icall_System_Reflection_RuntimeAssembly_GetExportedTypes_raw,
// token 11878,
ves_icall_System_Reflection_RuntimeAssembly_GetInfo_raw,
// token 11880,
ves_icall_System_Reflection_RuntimeAssembly_GetManifestResourceInternal_raw,
// token 11881,
ves_icall_System_Reflection_Assembly_GetManifestModuleInternal_raw,
// token 11882,
ves_icall_System_Reflection_RuntimeAssembly_GetModulesInternal_raw,
// token 11889,
ves_icall_System_Reflection_RuntimeCustomAttributeData_ResolveArgumentsInternal_raw,
// token 11903,
ves_icall_RuntimeEventInfo_get_event_info_raw,
// token 11923,
ves_icall_reflection_get_token_raw,
// token 11924,
ves_icall_System_Reflection_EventInfo_internal_from_handle_type_raw,
// token 11932,
ves_icall_RuntimeFieldInfo_ResolveType_raw,
// token 11934,
ves_icall_RuntimeFieldInfo_GetParentType_raw,
// token 11941,
ves_icall_RuntimeFieldInfo_GetFieldOffset_raw,
// token 11942,
ves_icall_RuntimeFieldInfo_GetValueInternal_raw,
// token 11945,
ves_icall_RuntimeFieldInfo_SetValueInternal_raw,
// token 11947,
ves_icall_RuntimeFieldInfo_GetRawConstantValue_raw,
// token 11952,
ves_icall_reflection_get_token_raw,
// token 11958,
ves_icall_get_method_info_raw,
// token 11959,
ves_icall_get_method_attributes,
// token 11966,
ves_icall_System_Reflection_MonoMethodInfo_get_parameter_info_raw,
// token 11968,
ves_icall_System_MonoMethodInfo_get_retval_marshal_raw,
// token 11980,
ves_icall_System_Reflection_RuntimeMethodInfo_GetMethodFromHandleInternalType_native_raw,
// token 11983,
ves_icall_RuntimeMethodInfo_get_name_raw,
// token 11984,
ves_icall_RuntimeMethodInfo_get_base_method_raw,
// token 11985,
ves_icall_reflection_get_token_raw,
// token 11996,
ves_icall_InternalInvoke_raw,
// token 12005,
ves_icall_RuntimeMethodInfo_GetPInvoke_raw,
// token 12011,
ves_icall_RuntimeMethodInfo_MakeGenericMethod_impl_raw,
// token 12012,
ves_icall_RuntimeMethodInfo_GetGenericArguments_raw,
// token 12013,
ves_icall_RuntimeMethodInfo_GetGenericMethodDefinition_raw,
// token 12015,
ves_icall_RuntimeMethodInfo_get_IsGenericMethodDefinition_raw,
// token 12016,
ves_icall_RuntimeMethodInfo_get_IsGenericMethod_raw,
// token 12033,
ves_icall_InvokeClassConstructor_raw,
// token 12035,
ves_icall_InternalInvoke_raw,
// token 12049,
ves_icall_reflection_get_token_raw,
// token 12070,
ves_icall_System_Reflection_RuntimeModule_GetGuidInternal_raw,
// token 12071,
ves_icall_System_Reflection_RuntimeModule_ResolveMethodToken_raw,
// token 12096,
ves_icall_RuntimeParameterInfo_GetTypeModifiers_raw,
// token 12101,
ves_icall_RuntimePropertyInfo_get_property_info_raw,
// token 12131,
ves_icall_reflection_get_token_raw,
// token 12132,
ves_icall_System_Reflection_RuntimePropertyInfo_internal_from_handle_type_raw,
// token 12674,
ves_icall_CustomAttributeBuilder_GetBlob_raw,
// token 12688,
ves_icall_DynamicMethod_create_dynamic_method_raw,
// token 12783,
ves_icall_AssemblyBuilder_basic_init_raw,
// token 12784,
ves_icall_AssemblyBuilder_UpdateNativeCustomAttributes_raw,
// token 12999,
ves_icall_ModuleBuilder_basic_init_raw,
// token 13000,
ves_icall_ModuleBuilder_set_wrappers_type_raw,
// token 13007,
ves_icall_ModuleBuilder_getUSIndex_raw,
// token 13008,
ves_icall_ModuleBuilder_getToken_raw,
// token 13009,
ves_icall_ModuleBuilder_getMethodToken_raw,
// token 13015,
ves_icall_ModuleBuilder_RegisterToken_raw,
// token 13112,
ves_icall_TypeBuilder_create_runtime_class_raw,
// token 13613,
ves_icall_System_IO_Stream_HasOverriddenBeginEndRead_raw,
// token 13614,
ves_icall_System_IO_Stream_HasOverriddenBeginEndWrite_raw,
// token 14064,
ves_icall_System_Diagnostics_Debugger_IsLogging,
// token 14065,
ves_icall_System_Diagnostics_Debugger_Log,
// token 14070,
ves_icall_System_Diagnostics_StackFrame_GetFrameInfo,
// token 14080,
ves_icall_System_Diagnostics_StackTrace_GetTrace,
// token 15036,
ves_icall_Mono_RuntimeClassHandle_GetTypeFromClass,
// token 15057,
ves_icall_Mono_RuntimeGPtrArrayHandle_GPtrArrayFree,
// token 15059,
ves_icall_Mono_SafeStringMarshal_StringToUtf8,
// token 15061,
ves_icall_Mono_SafeStringMarshal_GFree,
};
static uint8_t corlib_icall_flags [] = {
0,
0,
0,
0,
0,
4,
4,
0,
4,
0,
4,
4,
4,
0,
0,
0,
4,
4,
4,
4,
4,
0,
4,
0,
0,
0,
4,
0,
4,
4,
4,
4,
0,
4,
4,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
0,
4,
4,
4,
4,
4,
4,
4,
4,
0,
4,
4,
0,
0,
4,
4,
4,
4,
4,
4,
4,
4,
4,
0,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
4,
4,
4,
4,
4,
4,
4,
0,
4,
4,
4,
4,
4,
0,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
0,
0,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
0,
4,
4,
4,
4,
0,
4,
4,
4,
4,
4,
0,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
0,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
4,
0,
0,
0,
0,
0,
0,
0,
0,
};
