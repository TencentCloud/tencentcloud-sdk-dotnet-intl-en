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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class CustomField : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Type of the custom log field. Data is extracted from the specified position in HTTP requests and responses. Valid values:
        /// <li>ReqHeader: extracts the value of the specified field from the HTTP request header.</li>
        /// <li>RspHeader: extracts the value of the specified field from the HTTP response header.</li>
        /// <li>Cookie: extracts the value of the specified field from the Cookie.</li>
        /// <li>ReqBody: extracts the specified content from the HTTP request body through Google RE2 regular expression.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Definition of the field value based on the field type (Name). Case-sensitive.
        /// <li>When the field type is ReqHeader, RspHeader, or Cookie, enter the name of the parameter whose value is to be extracted, for example, Accept-Language. You can enter 1 to 100 characters. The value must start with a letter, contain only letters, digits, and hyphens (-), and end with a letter or digit.</li>
        /// <li>When the field type is ReqBody, enter the Google RE2 regular expression. The maximum length of the regular expression is 4 KB.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// Indicates whether to ship this field. If not specified, this field will not be shipped.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
        }
    }
}

