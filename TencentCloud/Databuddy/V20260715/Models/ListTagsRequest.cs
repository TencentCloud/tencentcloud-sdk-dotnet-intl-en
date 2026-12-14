/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ListTagsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID (required)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>List of tag IDs (optional, exact filter, pass multiple IDs in an array)<br>Source: Items[].TagId returned by ListTags or TagIds[] returned by CreateTags</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public string[] TagIds{ get; set; }

        /// <summary>
        /// <p>List of tag names (optional, exact query, pass multiple names in an array; KeyWord takes precedence)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagNames")]
        public string[] TagNames{ get; set; }

        /// <summary>
        /// <p>Management status filter (optional, no filtering if not passed)</p><p>Enum values:</p><ul><li>1: UNCONTROLLED: Unmanaged</li><li>2: SYSTEM_CONTROLLED: System-defined and managed</li><li>3: CUSTOMER_CONTROLLED: User-defined and managed</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Control")]
        public long? Control{ get; set; }

        /// <summary>
        /// <p>List of tag types (optional, multiple selection, types 1 and 2 are queried by default if not passed)</p><p>Enum values:</p><ul><li>1: GOVERNANCE_LABEL: Governance tag</li><li>2: CUSTOM_LABEL: Custom tag</li><li>3: PROPERTY_LABEL: Property tag</li><li>4: DESENSITIZATION_LABEL: Desensitization tag</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Types")]
        public long?[] Types{ get; set; }

        /// <summary>
        /// <p>Deprecated. Use Keyword instead. Keyword (optional, fuzzy query by tag name, takes precedence over TagNames)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyWord")]
        public string KeyWord{ get; set; }

        /// <summary>
        /// <p>List of sorting methods (optional). By default, sorted by ID in descending order. Each item is in the format of "FieldName Direction"</p><p>Supported fields:</p><ul><li>CreateTime: Creation time</li><li>Id: Tag ID</li></ul><p>Supported directions: asc (ascending) and desc (descending), case-insensitive</p><p>⚠️ A parameter error is returned if the field name or direction is invalid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string[] OrderBy{ get; set; }

        /// <summary>
        /// <p>Source type filter (optional, no filtering if not passed)</p><p>Enum values:</p><ul><li>1: System tag (injected during system initialization)</li><li>2: Custom tag (created by users)</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceTypes")]
        public long?[] SourceTypes{ get; set; }

        /// <summary>
        /// <p>Security compliance filter (optional, only valid for Type=4 desensitization tags, no filtering if not passed, case-sensitive)</p><p>Enum values:</p><ul><li>PII: Personally identifiable information</li><li>GDPR: EU General Data Protection Regulation</li><li>HIPAA: U.S. Health Insurance Portability and Accountability Act</li><li>PCI-DSS: Payment Card Industry Data Security Standard</li><li>CCPA: California Consumer Privacy Act</li><li>PDPA: Personal Data Protection Act</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityTypes")]
        public string[] SecurityTypes{ get; set; }

        /// <summary>
        /// <p>Policy association status filter (optional, only valid for Type=4 desensitization tags)</p><p>Enum values:</p><ul><li>0: No filtering (default)</li><li>1: Associated with a desensitization policy</li><li>2: Not associated with a desensitization policy</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyBindStatus")]
        public long? PolicyBindStatus{ get; set; }

        /// <summary>
        /// <p>Whether to query tenant-shared tags (optional): true - tags shared across workspaces, false - tags in the current workspace</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Shared")]
        public bool? Shared{ get; set; }

        /// <summary>
        /// <p>Page number (optional), starting from 1. Default value: 1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>Number of returned items per page (optional). Default value: 10. Minimum value: 10. Maximum value: 200</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>Keyword (optional, fuzzy query by tag name, takes precedence over TagNames)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
            this.SetParamArraySimple(map, prefix + "TagNames.", this.TagNames);
            this.SetParamSimple(map, prefix + "Control", this.Control);
            this.SetParamArraySimple(map, prefix + "Types.", this.Types);
            this.SetParamSimple(map, prefix + "KeyWord", this.KeyWord);
            this.SetParamArraySimple(map, prefix + "OrderBy.", this.OrderBy);
            this.SetParamArraySimple(map, prefix + "SourceTypes.", this.SourceTypes);
            this.SetParamArraySimple(map, prefix + "SecurityTypes.", this.SecurityTypes);
            this.SetParamSimple(map, prefix + "PolicyBindStatus", this.PolicyBindStatus);
            this.SetParamSimple(map, prefix + "Shared", this.Shared);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
        }
    }
}

