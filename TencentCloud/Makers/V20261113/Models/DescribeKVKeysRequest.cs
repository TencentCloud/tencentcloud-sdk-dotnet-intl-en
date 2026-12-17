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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class DescribeKVKeysRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Site ID. It must be explicitly specified and contain at least one non-whitespace character.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>ID of the KV namespace under the site. It must contain at least one non-whitespace character.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceId")]
        public string NamespaceId{ get; set; }

        /// <summary>
        /// <p>Filter by key prefix. Omit this parameter to disable filtering. If provided, it must be 1–512 bytes of UTF-8 text, with spaces preserved. C0/C1 control characters (including DEL) and unpaired UTF-16 surrogates are not allowed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prefix")]
        public string Prefix{ get; set; }

        /// <summary>
        /// <p>Opaque pagination cursor. It must be 1–4096 bytes of UTF-8 text, and unpaired UTF-16 surrogates are not allowed. Omit this parameter for the first page. For subsequent pages, pass the non-empty NextCursor from the previous page as-is. Do not pass an empty string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cursor")]
        public string Cursor{ get; set; }

        /// <summary>
        /// <p>Maximum number of keys to return per page. If omitted, the default value is 20. Valid range: 1–1000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "NamespaceId", this.NamespaceId);
            this.SetParamSimple(map, prefix + "Prefix", this.Prefix);
            this.SetParamSimple(map, prefix + "Cursor", this.Cursor);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

