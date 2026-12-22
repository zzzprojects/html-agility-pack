// Description: Html Agility Pack - HTML Parsers, selectors, traversors, manupulators.
// Website & Documentation: https://html-agility-pack.net
// Forum & Issues: https://github.com/zzzprojects/html-agility-pack
// License: https://github.com/zzzprojects/html-agility-pack/blob/master/LICENSE
// More projects: https://zzzprojects.com/
// Copyright © ZZZ Projects Inc. All rights reserved.

#if !METRO && !NETSTANDARD1_3

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.XPath;

#if NET8_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif

namespace HtmlAgilityPack
{
    public partial class HtmlNode
    {
#if NET8_0_OR_GREATER
        private const string EncapsulatorRequiresUnreferencedCodeMessage =
            "GetEncapsulatedData uses reflection to instantiate the target type and the types of its XPath-annotated properties (recursively), and to discover their properties. These members may be trimmed.";
        private const string EncapsulatorRequiresDynamicCodeMessage =
            "GetEncapsulatedData creates List<T> instances for IEnumerable<T> properties at runtime. The native code for these instantiations might not be available.";

#endif
        /// <summary>
        /// Fill an object and go through it's properties and fill them too.
        /// </summary>
        /// <typeparam name="T">Type of object to want to fill. It should have atleast one property that defined XPath.</typeparam>
        /// <returns>Returns an object of type T including Encapsulated data.</returns>
        /// <exception cref="ArgumentException">Why it's thrown.</exception>
        /// <exception cref="ArgumentNullException">Why it's thrown.</exception>
        /// <exception cref="MissingMethodException"><see cref="MissingMethodException"/></exception>
        /// <exception cref="MissingXPathException"><see cref="MissingXPathException"/></exception>
        /// <exception cref="XPathException">see XPathExeption.</exception>
        /// <exception cref="NodeNotFoundException"><see cref="NodeNotFoundException"/></exception>
        /// <exception cref="NodeAttributeNotFoundException"><see cref="NodeAttributeNotFoundException"/></exception>
        /// <exception cref="FormatException">Why it's thrown.</exception>
        /// <exception cref="Exception">Why it's thrown.</exception>
        /// <exception cref="InvalidNodeReturnTypeException"><see cref="InvalidNodeReturnTypeException"/></exception>
#if NET8_0_OR_GREATER
        [RequiresUnreferencedCode(EncapsulatorRequiresUnreferencedCodeMessage)]
        [RequiresDynamicCode(EncapsulatorRequiresDynamicCodeMessage)]
        public T? GetEncapsulatedData<T>()
#else
        public T GetEncapsulatedData<T>()
#endif
        {
#if NET8_0_OR_GREATER
            return (T?)GetEncapsulatedData(typeof(T), null);
#else
            return (T)GetEncapsulatedData(typeof(T), null);
#endif
        }


        /// <summary>
        /// Fill an object and go through it's properties and fill them too.
        /// </summary>
        /// <typeparam name="T">Type of object to want to fill. It should have atleast one property that defined XPath.</typeparam>
        /// <param name="htmlDocument">If htmlDocument includes data , leave this parameter null. Else pass your specific htmldocument.</param>
        /// <returns>Returns an object of type T including Encapsulated data.</returns>
        /// <exception cref="ArgumentException">Why it's thrown.</exception>
        /// <exception cref="ArgumentNullException">Why it's thrown.</exception>
        /// <exception cref="MissingMethodException"><see cref="MissingMethodException"/></exception>
        /// <exception cref="MissingXPathException"><see cref="MissingXPathException"/></exception>
        /// <exception cref="XPathException">see XPathExeption.</exception>
        /// <exception cref="NodeNotFoundException"><see cref="NodeNotFoundException"/></exception>
        /// <exception cref="NodeAttributeNotFoundException"><see cref="NodeAttributeNotFoundException"/></exception>
        /// <exception cref="FormatException">Why it's thrown.</exception>
        /// <exception cref="Exception">Why it's thrown.</exception>
        /// <exception cref="InvalidNodeReturnTypeException"><see cref="InvalidNodeReturnTypeException"/></exception>
#if NET8_0_OR_GREATER
        [RequiresUnreferencedCode(EncapsulatorRequiresUnreferencedCodeMessage)]
        [RequiresDynamicCode(EncapsulatorRequiresDynamicCodeMessage)]
        public T? GetEncapsulatedData<T>(HtmlDocument htmlDocument)
#else
        public T GetEncapsulatedData<T>(HtmlDocument htmlDocument)
#endif
        {
#if NET8_0_OR_GREATER
            return (T?)GetEncapsulatedData(typeof(T), htmlDocument);
#else
            return (T)GetEncapsulatedData(typeof(T), htmlDocument);
#endif
        }



        /// <summary>
        /// Fill an object and go through it's properties and fill them too.
        /// </summary>
        /// <param name="targetType">Type of object to want to fill. It should have atleast one property that defined XPath.</param>
        /// <param name="htmlDocument">If htmlDocument includes data , leave this parameter null. Else pass your specific htmldocument.</param>
        /// <returns>Returns an object of type targetType including Encapsulated data.</returns>
        /// <exception cref="ArgumentException">Why it's thrown.</exception>
        /// <exception cref="ArgumentNullException">Why it's thrown.</exception>
        /// <exception cref="MissingMethodException"><see cref="MissingMethodException"/></exception>
        /// <exception cref="MissingXPathException"><see cref="MissingXPathException"/></exception>
        /// <exception cref="XPathException">see XPathExeption.</exception>
        /// <exception cref="NodeNotFoundException"><see cref="NodeNotFoundException"/></exception>
        /// <exception cref="NodeAttributeNotFoundException"><see cref="NodeAttributeNotFoundException"/></exception>
        /// <exception cref="FormatException">Why it's thrown.</exception>
        /// <exception cref="Exception">Why it's thrown.</exception>
        /// <exception cref="InvalidNodeReturnTypeException"><see cref="InvalidNodeReturnTypeException"/></exception>
#if NET8_0_OR_GREATER
        [RequiresUnreferencedCode(EncapsulatorRequiresUnreferencedCodeMessage)]
        [RequiresDynamicCode(EncapsulatorRequiresDynamicCodeMessage)]
        public object? GetEncapsulatedData(Type targetType, HtmlDocument? htmlDocument = null)
#else
        public object GetEncapsulatedData(Type targetType, HtmlDocument htmlDocument = null)
#endif
        {

            #region SettingPrerequisite

            if (targetType == null)
            {
                throw new ArgumentNullException("Parameter targetType is null");
            }

            HtmlDocument source;

            if (htmlDocument == null)
            {
                source = OwnerDocument;
            }
            else
            {
                source = htmlDocument;
            }


#if NET8_0_OR_GREATER
            object? targetObject;
#else
            object targetObject;
#endif

            if (targetType.IsInstantiable() == false) // if it can not create instanse of T because of lack of constructor in type T.
            {
                throw new MissingMethodException("Parameterless Constructor excpected for " + targetType.FullName);
            }
            else
            {
                targetObject = Activator.CreateInstance(targetType);
            }

            #endregion SettingPrerequisite

            #region targetObject_Defined_XPath
            if (targetType.IsDefinedAttribute(typeof(HasXPathAttribute)) == true) // Object has xpath attribute (Defined HasXPath)
            {

                // Store list of properties that defined xpath attribute
                IEnumerable<PropertyInfo> validProperties = targetType.GetPropertiesDefinedXPath();
                if (validProperties.CountOfIEnumerable() == 0) // if no XPath property exist in type T while T defined HasXpath attribute.
                {
                    throw new MissingXPathException("Type " + targetType.FullName +
                        " defined HasXPath Attribute but it does not have any property with XPath Attribte.");
                }
                else
                {
                    // Fill targetObject variable Properties ( T targetObject )
                    foreach (PropertyInfo propertyInfo in validProperties)
                    {
                        // Get xpath attribute from valid properties
                        // for .Net old versions:
#if NET8_0_OR_GREATER
                        XPathAttribute? xPathAttribute = (propertyInfo.GetCustomAttributes(typeof(XPathAttribute), false) as IList)[0] as XPathAttribute;
#else
                        XPathAttribute xPathAttribute = (propertyInfo.GetCustomAttributes(typeof(XPathAttribute), false) as IList)[0] as XPathAttribute;
#endif


                        #region Property_IsNOT_IEnumerable
                        if (propertyInfo.IsIEnumerable() == false) // Property is None-IEnumerable
                        {
#if NET8_0_OR_GREATER
                            HtmlNode? htmlNode = null;
#else
                            HtmlNode htmlNode = null;
#endif

                            // try to fill htmlNode based on XPath given
                            try
                            {
                                htmlNode = source.DocumentNode.SelectSingleNode(xPathAttribute.XPath);
                            }
                            catch (XPathException ex) // if it can not select node based on given xpath
                            {
                                throw new XPathException(ex.Message + " That means you have a syntax error in XPath property of this Property : " +
                                    propertyInfo.PropertyType.FullName + " " + propertyInfo.Name);
                            }
                            catch (Exception ex)
                            {
                                throw new NodeNotFoundException("Cannot find node with giving XPath to bind to " +
                                    propertyInfo.PropertyType.FullName + " " + propertyInfo.Name, ex);
                            }


                            if (htmlNode == null) // If Encapsulator could not find Node.
                            {
                                if (propertyInfo.IsDefined(typeof(SkipNodeNotFoundAttribute), false) == true)
                                {
                                    // set default value.
                                    //throw new Exception("Okey !");
                                }
                                else
                                {
                                    throw new NodeNotFoundException("Cannot find node with giving XPath to bind to " +
                                    propertyInfo.PropertyType.FullName + " " + propertyInfo.Name);
                                }

                            }
                            else // if htmlNode is not null (Encapsulator find the Node)
                            {

                                #region Property_Is_HasXPath_UserDefinedClass
                                // Property is None-IEnumerable HasXPath-user-defined class
                                if (propertyInfo.PropertyType.IsDefinedAttribute(typeof(HasXPathAttribute)) == true)
                                {
                                    HtmlDocument innerHtmlDocument = new HtmlDocument();

                                    innerHtmlDocument.LoadHtml(Tools.GetHtmlForEncapsulation(
                                        htmlNode,
                                        xPathAttribute.IsNodeReturnTypeExplicitlySet ? xPathAttribute.NodeReturnType : ReturnType.InnerHtml));

#if NET8_0_OR_GREATER
                                    object? o = GetEncapsulatedData(propertyInfo.PropertyType, innerHtmlDocument);
#else
                                    object o = GetEncapsulatedData(propertyInfo.PropertyType, innerHtmlDocument);
#endif

                                    propertyInfo.SetValue(targetObject, o, null);
                                }
                                #endregion Property_Is_HasXPath_UserDefinedClass

                                #region Property_Is_SimpleType
                                // Property is None-IEnumerable value-type or .Net class or user-defined class.
                                // AND does not deifned xpath and shouldn't have property that defined xpath.
                                else
                                {
#if NET8_0_OR_GREATER
                                    string? result;
#else
                                    string result = string.Empty;
#endif

                                    if (xPathAttribute.AttributeName == null) // It target value of HTMLTag
                                    {
                                        result = Tools.GetNodeValueBasedOnXPathReturnType<string>(htmlNode, xPathAttribute);
                                    }
                                    else // It target attribute of HTMLTag
                                    {
                                        ThrowIfNodeReturnTypeIsExplicitlySetWhenAttributeNameIsGiven(xPathAttribute);
                                        result = htmlNode.GetAttributeValue(xPathAttribute.AttributeName, null);
                                    }

                                    if (result == null)
                                    {
                                        throw new NodeAttributeNotFoundException("Can not find " +
                                            xPathAttribute.AttributeName + " Attribute in " + htmlNode.Name +
                                            " related to " + propertyInfo.PropertyType.FullName + " " + propertyInfo.Name);
                                    }


                                    object resultCastedToTargetPropertyType;

                                    try
                                    {
                                        resultCastedToTargetPropertyType = Tools.ChangeType(result, propertyInfo.PropertyType);
                                    }
                                    catch (FormatException)
                                    {
                                        throw new FormatException("Can not convert Invalid string to " + propertyInfo.PropertyType.FullName + " " + propertyInfo.Name);
                                    }
                                    catch (Exception ex)
                                    {
                                        throw new Exception("Unhandled Exception : " + ex.Message);
                                    }



                                    propertyInfo.SetValue(targetObject, resultCastedToTargetPropertyType, null);
                                }
                                #endregion Property_Is_SimpleType
                            }

                        }
                        #endregion Property_IsNOT_IEnumerable


                        #region Property_Is_IEnumerable
                        else // Property is IEnumerable<T>
                        {
#if NET8_0_OR_GREATER
                            IList<Type>? T_Types = propertyInfo.GetGenericTypes() as IList<Type>; // Get T type
#else
                            IList<Type> T_Types = propertyInfo.GetGenericTypes() as IList<Type>; // Get T type
#endif

                            if (T_Types == null || T_Types.Count == 0)
                            {
                                throw new ArgumentException(propertyInfo.Name + " should have one generic argument.");
                            }

                            else if (T_Types.Count > 1)
                            {
                                throw new ArgumentException(propertyInfo.Name + " should have one generic argument.");
                            }

                            else if (T_Types.Count == 1) // It is NOT something like Dictionary<Tkey , Tvalue>
                            {
#if NET8_0_OR_GREATER
                                HtmlNodeCollection? nodeCollection;
#else
                                HtmlNodeCollection nodeCollection;
#endif

                                // try to fill nodeCollection based on given xpath.
                                try
                                {
                                    nodeCollection = source.DocumentNode.SelectNodes(xPathAttribute.XPath);
                                }
                                catch (XPathException ex)
                                {
                                    throw new XPathException(ex.Message + " That means you have a syntax error in XPath property of this Property : " +
                                        propertyInfo.PropertyType.FullName + " " + propertyInfo.Name);
                                }
                                catch (Exception ex)
                                {
                                    throw new NodeNotFoundException("Cannot find node with giving XPath to bind to " +
                                        propertyInfo.PropertyType.FullName + " " + propertyInfo.Name, ex);
                                }


                                if (nodeCollection == null || nodeCollection.Count == 0)
                                {
                                    if (propertyInfo.IsDefined(typeof(SkipNodeNotFoundAttribute), false) == true)
                                    {
                                        // set default value.
                                        //throw new Exception("Okey !");
                                    }
                                    else
                                    {
                                        throw new NodeNotFoundException("Cannot find node with giving XPath to bind to " +
                                        propertyInfo.PropertyType.FullName + " " + propertyInfo.Name);
                                    }
                                }
                                else
                                {
                                    IList result = T_Types[0].CreateIListOfType();

                                    #region Property_Is_IEnumerable<HasXPath-UserDefinedClass>
                                    if (T_Types[0].IsDefinedAttribute(typeof(HasXPathAttribute)) == true) // T is IEnumerable HasXPath-user-defined class (T type Defined XPath properties)
                                    {
                                        foreach (HtmlNode node in nodeCollection)
                                        {
                                            HtmlDocument innerHtmlDocument = new HtmlDocument();
                                            innerHtmlDocument.LoadHtml(Tools.GetHtmlForEncapsulation(
                                                node,
                                                xPathAttribute.IsNodeReturnTypeExplicitlySet ? xPathAttribute.NodeReturnType : ReturnType.InnerHtml));

#if NET8_0_OR_GREATER
                                            object? o = GetEncapsulatedData(T_Types[0], innerHtmlDocument);
#else
                                            object o = GetEncapsulatedData(T_Types[0], innerHtmlDocument);
#endif

                                            result.Add(o);
                                        }
                                    }
                                    #endregion Property_Is_IEnumerable<HasXPath-UserDefinedClass>

                                    #region Property_Is_IEnumerable<SimpleClass>
                                    else // T is value-type or .Net class or user-defined class ( without xpath )
                                    {
                                        if (xPathAttribute.AttributeName == null) // It target value
                                        {
                                            try
                                            {
                                                result = Tools.GetNodesValuesBasedOnXPathReturnType(nodeCollection, xPathAttribute, T_Types[0]);
                                            }
                                            catch (FormatException)
                                            {
                                                throw new FormatException("Can not convert Invalid string in node collection to " + T_Types[0].FullName + " " + propertyInfo.Name);
                                            }
                                            catch (Exception ex)
                                            {
                                                throw new Exception("Unhandled Exception : " + ex.Message);
                                            }
                                        }
                                        else // It target attribute
                                        {
                                            ThrowIfNodeReturnTypeIsExplicitlySetWhenAttributeNameIsGiven(xPathAttribute);

                                            foreach (HtmlNode node in nodeCollection)
                                            {
#if NET8_0_OR_GREATER
                                                string? nodeAttributeValue = node.GetAttributeValue(xPathAttribute.AttributeName, null);
#else
                                                string nodeAttributeValue = node.GetAttributeValue(xPathAttribute.AttributeName, null);
#endif

                                                if (nodeAttributeValue == null)
                                                {
                                                    throw new NodeAttributeNotFoundException("Can not find " + xPathAttribute.AttributeName + " Attribute in " + node.Name + " related to " +
                                                    propertyInfo.PropertyType.FullName + " " + propertyInfo.Name);
                                                }

                                                object resultCastedToTargetPropertyType;


                                                try
                                                {
                                                    resultCastedToTargetPropertyType = Tools.ChangeType(nodeAttributeValue, T_Types[0]);
                                                }
                                                catch (FormatException) // if it can not cast result(string) to type of property.
                                                {
                                                    throw new FormatException("Can not convert Invalid string to " + T_Types[0].FullName + " " + propertyInfo.Name);
                                                }
                                                catch (Exception ex)
                                                {
                                                    throw new Exception("Unhandled Exception : " + ex.Message);
                                                }


                                                result.Add(resultCastedToTargetPropertyType);
                                            }
                                        }
                                    }
                                    #endregion Property_Is_IEnumerable<SimpleClass>

                                    if (result == null || result.Count == 0)
                                    {
                                        throw new Exception("Cannot fill " + propertyInfo.PropertyType.FullName + " " + propertyInfo.Name + " because it is null.");
                                    }

                                    propertyInfo.SetValue(targetObject, result, null);
                                }

                            }
                        }
                        #endregion Property_Is_IEnumerable
                    }

                    return targetObject;
                }
            }
            #endregion targetObject_Defined_XPath

            #region targetObject_NOTDefined_XPath
            else // Object doesen't have xpath attribute
            {
                throw new MissingXPathException("Type T must define HasXPath attribute and include properties with XPath attribute.");
            }
            #endregion targetObject_NOTDefined_XPath
        }


        private static void ThrowIfNodeReturnTypeIsExplicitlySetWhenAttributeNameIsGiven(XPathAttribute xPathAttr)
        {
            if (xPathAttr.IsNodeReturnTypeExplicitlySet && !string.IsNullOrEmpty(xPathAttr.AttributeName))
            {
                throw new InvalidNodeReturnTypeException("Specifying a ReturnType value not allowed for XPathAttribute annotations targeting element attributes");
            }
        }
    }



    /// <summary>
    /// Includes tools that GetEncapsulatedData method uses them.
    /// </summary>
    internal static class Tools
    {

        /// <summary>
        /// Determine if a type define an attribute or not , supporting both .NetStandard and .NetFramework2.0
        /// </summary>
        /// <param name="type">Type you want to test it.</param>
        /// <param name="attributeType">Attribute that type must have or not.</param>
        /// <returns>If true , The type parameter define attributeType parameter.</returns>
        internal static bool IsDefinedAttribute(this Type type, Type attributeType)
        {

            if (type == null)
            {
                throw new ArgumentNullException("Parameter type is null when checking type defined attributeType or not.");
            }

            if (attributeType == null)
            {
                throw new ArgumentNullException("Parameter attributeType is null when checking type defined attributeType or not.");
            }

#if !(NETSTANDARD1_3 || NETSTANDARD1_6)
            if (type.IsDefined(attributeType, false) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
#endif


#if NETSTANDARD1_3 || NETSTANDARD1_6
            if (type.GetTypeInfo().IsDefined(attributeType) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
#endif

            throw new Exception("Can't Target any platform when checking " + type.FullName + " is a " + attributeType.FullName + " or not.");
        }


        /// <summary>
        /// Retrive properties of type that defined <see cref="XPathAttribute"/>.
        /// </summary>
        /// <param name="type">Type that you want to find it's XPath-Defined properties.</param>
        /// <returns>IEnumerable of property infos of a type , that defined specific attribute.</returns>
#if NET8_0_OR_GREATER
        internal static IEnumerable<PropertyInfo> GetPropertiesDefinedXPath([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] this Type type)
#else
        internal static IEnumerable<PropertyInfo> GetPropertiesDefinedXPath(this Type type)
#endif
        {
            if (type == null)
            {
                throw new ArgumentNullException("Parameter type is null while retrieving properties defined XPathAttribute of Type type.");
            }

#if NET8_0_OR_GREATER
            PropertyInfo[]? properties = null;
#else
            PropertyInfo[] properties = null;
#endif


#if !(NETSTANDARD1_3 || NETSTANDARD1_6)
            properties = type.GetProperties();
#endif


#if NETSTANDARD1_3 || NETSTANDARD1_6
            properties = type.GetTypeInfo().GetProperties();
#endif


            return properties.HAPWhere(x => x.IsDefined(typeof(XPathAttribute), false) == true);

            throw new Exception("Can't Target any platform while retrieving properties defined XPathAttribute of Type type.");
        }


        /// <summary>
        /// Determine if a <see cref="PropertyInfo"/> has implemented <see cref="IEnumerable"/> BUT <see cref="string"/> is considered as NONE-IEnumerable !
        /// </summary>
        /// <param name="propertyInfo">The property info you want to test.</param>
        /// <returns>True if property info is IEnumerable.</returns>
        internal static bool IsIEnumerable(this PropertyInfo propertyInfo)
        {
            //return propertyInfo.PropertyType.GetInterface(typeof(IEnumerable<>).FullName) != null;

            if (propertyInfo == null)
            {
                throw new ArgumentNullException("Parameter propertyInfo is null while checking propertyInfo for being IEnumerable or not.");
            }


            if (propertyInfo.PropertyType == typeof(string))
            {
                return false;
            }
            else
            {
#if !(NETSTANDARD1_3 || NETSTANDARD1_6)
                return typeof(IEnumerable).IsAssignableFrom(propertyInfo.PropertyType);
#endif


#if NETSTANDARD1_3 || NETSTANDARD1_6
                return typeof(IEnumerable).GetTypeInfo().IsAssignableFrom(propertyInfo.PropertyType);
#endif

                throw new Exception("Can't Target any platform while checking propertyInfo for being IEnumerable or not.");
            }
        }


        /// <summary>
        /// Returns T type(first generic type) of <see cref="IEnumerable{T}"/> or <see cref="List{T}"/>.
        /// </summary>
        /// <param name="propertyInfo">IEnumerable-Implemented property</param>
        /// <returns>List of generic types.</returns>
        internal static IEnumerable<Type> GetGenericTypes(this PropertyInfo propertyInfo)
        {

            if (propertyInfo == null)
            {
                throw new ArgumentNullException("Parameter propertyInfo is null while Getting generic types of Property.");
            }

#if !(NETSTANDARD1_3 || NETSTANDARD1_6)
            return propertyInfo.PropertyType.GetGenericArguments();
#endif


#if NETSTANDARD1_3 || NETSTANDARD1_6
            return propertyInfo.PropertyType.GetTypeInfo().GetGenericArguments();
#endif

            throw new Exception("Can't Target any platform while Getting generic types of Property.");
        }


        /// <summary>
        /// Find and Return a mehtod that defined in a class by it's name.
        /// </summary>
        /// <param name="type">Type of class include requested method.</param>
        /// <param name="methodName">Name of requested method as string.</param>
        /// <returns>Method info of requested method.</returns>
#if NET8_0_OR_GREATER
        internal static MethodInfo? GetMethodByItsName([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] this Type type, string methodName)
#else
        internal static MethodInfo GetMethodByItsName(this Type type, string methodName)
#endif
        {
            if (type == null)
            {
                throw new ArgumentNullException("Parameter type is null while Getting method from it.");
            }

            if (methodName == null || methodName == "")
            {
                throw new ArgumentNullException("Parameter methodName is null while Getting method from Type type.");
            }

#if !(NETSTANDARD1_3 || NETSTANDARD1_6)
            return type.GetMethod(methodName);
#endif


#if NETSTANDARD1_3 || NETSTANDARD1_6
            return type.GetTypeInfo().GetMethod(methodName);
#endif

            throw new Exception("Can't Target any platform while getting Method methodName from Type type.");
        }


        /// <summary>
        /// Create <see cref="IList"/> of given type.
        /// </summary>
        /// <param name="type">Type that you want to make a List of it.</param>
        /// <returns>Returns IList of given type.</returns>
#if NET8_0_OR_GREATER
        [RequiresDynamicCode("Creates a List<T> instantiation at runtime.")]
#endif
        internal static IList CreateIListOfType(this Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException("Parameter type is null while creating List<type>.");
            }

            Type listType = typeof(List<>);
            Type constructedListType = listType.MakeGenericType(type);
            return Activator.CreateInstance(constructedListType) as IList;
        }





        /// <summary>
        /// Returns the part of value of <see cref="HtmlNode"/> you want as .
        /// </summary>
        /// <param name="htmlNode">A htmlNode instance.</param>
        /// <param name="xPathAttribute">Attribute that includes ReturnType</param>
        /// <returns>String that choosen from HtmlNode as result.</returns>
        internal static T GetNodeValueBasedOnXPathReturnType<T>(HtmlNode htmlNode, XPathAttribute xPathAttribute)
        {
            if (htmlNode == null)
            {
                throw new ArgumentNullException("parameter html node is null");
            }

            if (xPathAttribute == null)
            {
                throw new ArgumentNullException("parameter xpathAttribute is null");
            }

            return (T)Convert.ChangeType(GetHtmlForEncapsulation(htmlNode, xPathAttribute.NodeReturnType), typeof(T));
        }


        internal static object ChangeType(string value, Type targetType)
        {
            return Convert.ChangeType(value, Nullable.GetUnderlyingType(targetType) ?? targetType);
        }

        /// <summary>
        /// Returns parts of values of <see cref="HtmlNode"/> you want as <see cref="IList{T}"/>.
        /// </summary>
        /// <param name="htmlNodeCollection"><see cref="HtmlNodeCollection"/> that you want to retrive each <see cref="HtmlNode"/> value.</param>
        /// <param name="xPathAttribute">A <see cref="XPathAttribute"/> instnce incules <see cref="ReturnType"/>.</param>
        /// <param name="listGenericType">Type of IList generic you want.</param>
        /// <returns></returns>
#if NET8_0_OR_GREATER
        [RequiresDynamicCode("Creates a List<T> instantiation at runtime.")]
#endif
        internal static IList GetNodesValuesBasedOnXPathReturnType(HtmlNodeCollection htmlNodeCollection, XPathAttribute xPathAttribute, Type listGenericType)
        {
            if (htmlNodeCollection == null || htmlNodeCollection.Count == 0)
            {
                throw new ArgumentNullException("parameter htmlNodeCollection is null or empty.");
            }

            if (xPathAttribute == null)
            {
                throw new ArgumentNullException("parameter xpathAttribute is null");
            }


            IList result = listGenericType.CreateIListOfType();
            foreach (HtmlNode node in htmlNodeCollection)
            {
                result.Add(ChangeType(GetHtmlForEncapsulation(node, xPathAttribute.NodeReturnType), listGenericType));
            }
            return result;
        }


        /// <summary>
        /// Simulate Func method to use in Lambada Expression.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="arg"></param>
        /// <returns></returns>
        internal delegate TResult HAPFunc<T, TResult>(T arg);


        /// <summary>
        /// This method works like Where method in LINQ.
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <param name="source"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        internal static IEnumerable<TSource> HAPWhere<TSource>(this IEnumerable<TSource> source, HAPFunc<TSource, bool> predicate)
        {
            foreach (TSource item in source)
            {
                if (predicate(item))
                {
                    yield return item;
                }
            }
        }


        /// <summary>
        /// Check if the type can instantiated.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
#if NET8_0_OR_GREATER
        internal static bool IsInstantiable([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] this Type type)
#else
        internal static bool IsInstantiable(this Type type)
#endif
        {
            if (type == null)
            {
                throw new ArgumentNullException("type is null");
            }


#if !(NETSTANDARD1_3 || NETSTANDARD1_6)
            // checking for having parameterless constructor.
            if (type.GetConstructor(Type.EmptyTypes) == null)
            {
                return false;
            }
            else
            {
                return true;
            }
#endif


#if NETSTANDARD1_3 || NETSTANDARD1_6
            // checking for having parameterless constructor.
            if (type.GetTypeInfo().DeclaredConstructors.HAPWhere(x => x.GetParameters().Length == 0).CountOfIEnumerable() == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
#endif

            throw new Exception("Can't Target any platform while getting Method methodName from Type type.");


        }


        /// <summary>
        /// Returns count of elements stored in IEnumerable of T
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        internal static int CountOfIEnumerable<T>(this IEnumerable<T> source)
        {
            if (source == null)
            {
                throw new ArgumentNullException("Parameter source is null while counting the IEnumerable");
            }

            int counter = 0;
            foreach (T item in source)
            {
                counter++;
            }
            return counter;
        }

        /// <summary>
        /// Return html part of <see cref="HtmlNode"/> based on <see cref="ReturnType"/>
        /// </summary>
        /// <param name="node">A htmlNode instance.</param>
        /// <param name="returnType"><see cref="ReturnType"/></param>
        /// <returns>Html part</returns>
        /// <exception cref="IndexOutOfRangeException">Out of range to the <see cref="ReturnType"/></exception>
        internal static string GetHtmlForEncapsulation(HtmlNode node, ReturnType returnType)
        {
            switch (returnType)
            {
                case ReturnType.InnerText:
                    return node.InnerText;
                case ReturnType.InnerHtml:
                    return node.InnerHtml;
                case ReturnType.OuterHtml:
                    return node.OuterHtml;
                default:
                    throw new InvalidNodeReturnTypeException(string.Format("Invalid ReturnType value {0}", returnType));
            };
        }
    }


    /// <summary>
    /// Specify which part of <see cref="HtmlNode"/> is requested.
    /// </summary>
    public enum ReturnType
    {
        /// <summary>
        /// The text between the start and end tags of the object.
        /// </summary>
        InnerText,

        /// <summary>
        /// The HTML between the start and end tags of the object
        /// </summary>
        InnerHtml,

        /// <summary>
        /// The object and its content in HTML
        /// </summary>
        OuterHtml
    }


    /// <summary>
    /// Just mark and flag classes to show they have properties that defined <see cref="XPathAttribute"/>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class HasXPathAttribute : Attribute
    {

    }



    /// <summary>
    /// Includes XPath and <see cref="NodeReturnType"/>. XPath for finding html tags and <see cref="NodeReturnType"/> for specify which part of <see cref="HtmlNode"/> you want to return.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
    public sealed class XPathAttribute : Attribute
    {
        private ReturnType _nodeReturnType;
        internal bool IsNodeReturnTypeExplicitlySet { get; private set; }

        /// <summary>
        /// XPath Expression that is used to find related html node.
        /// </summary>
        public string XPath { get; }

        /// <summary>
        /// Html Attribute name
        /// </summary>
#if NET8_0_OR_GREATER
        public string? AttributeName { get; set; }
#else
        public string AttributeName { get; set; }
#endif

        /// <summary>
        /// The methode of output
        /// </summary>
        public ReturnType NodeReturnType
        {
            get => _nodeReturnType;
            set
            {
                _nodeReturnType = value;
                IsNodeReturnTypeExplicitlySet = true;
            }
        }

        /// <summary>
        /// Specify Xpath to find related Html Node.
        /// </summary>
        /// <param name="xpathString"></param>
        public XPathAttribute(string xpathString)
        {
            XPath = xpathString;
            _nodeReturnType = ReturnType.InnerText;
        }

        /// <summary>
        /// Specify Xpath to find related Html Node.
        /// </summary>
        /// <param name="xpathString"></param>
        /// <param name="nodeReturnType">Specify you want the output include html text too.</param>
        public XPathAttribute(string xpathString, ReturnType nodeReturnType)
        {
            XPath = xpathString;
            NodeReturnType = nodeReturnType;
        }

        /// <summary>
        /// Specify Xpath and Attribute to find related Html Node and its attribute value.
        /// </summary>
        /// <param name="xpathString"></param>
        /// <param name="attributeName"></param>
        public XPathAttribute(string xpathString, string attributeName)
        {
            XPath = xpathString;
            AttributeName = attributeName;
            _nodeReturnType = ReturnType.InnerText;
        }
    }


    /// <summary>
    /// Tagging a property with this Attribute make Encapsulator to ignore that property if it causes an error.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
    public sealed class SkipNodeNotFoundAttribute : Attribute
    {

    }



    /// <summary>
    /// Exception that often occures when there is no way to bind a XPath to a Html Tag.
    /// </summary>
    public class NodeNotFoundException : Exception
    {
        /// <summary>
        ///
        /// </summary>
        public NodeNotFoundException() { }

        /// <summary>
        ///
        /// </summary>
        /// <param name="message"></param>
        public NodeNotFoundException(string message) : base(message) { }

        /// <summary>
        ///
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public NodeNotFoundException(string message, Exception inner) : base(message, inner) { }
    }


    /// <summary>
    /// Exception that often occures when there is no way to bind a XPath to a HtmlTag Attribute.
    /// </summary>
    public class NodeAttributeNotFoundException : Exception
    {
        /// <summary>
        ///
        /// </summary>
        public NodeAttributeNotFoundException() { }

        /// <summary>
        ///
        /// </summary>
        /// <param name="message"></param>
        public NodeAttributeNotFoundException(string message) : base(message) { }

        /// <summary>
        ///
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public NodeAttributeNotFoundException(string message, Exception inner) : base(message, inner) { }
    }


    /// <summary>
    /// Exception that often occures when there is no property that assigned with XPath Property in Class.
    /// </summary>
    public class MissingXPathException : Exception
    {

        /// <summary>
        ///
        /// </summary>
        public MissingXPathException() { }

        /// <summary>
        ///
        /// </summary>
        /// <param name="message"></param>
        public MissingXPathException(string message) : base(message) { }

        /// <summary>
        ///
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public MissingXPathException(string message, Exception inner) : base(message, inner) { }
    }


    /// <summary>
    /// Exception that occurs when an XPathAttribute annotation has an invalid ReturnType specified.
    /// </summary>
    public class InvalidNodeReturnTypeException : Exception
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="message"></param>
        public InvalidNodeReturnTypeException(string message)
            : base(message) { }

        /// <summary>
        ///
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public InvalidNodeReturnTypeException(string message, Exception inner) : base(message, inner) { }
    }
}

#if FX20
namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Method |
    AttributeTargets.Class | AttributeTargets.Assembly)]
    public sealed class ExtensionAttribute : Attribute
    {
    }
}
#endif
#endif
