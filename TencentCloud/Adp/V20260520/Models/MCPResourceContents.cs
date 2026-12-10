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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class MCPResourceContents : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Binary content. Either this parameter or text must be specified.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Blob")]
        public string Blob{ get; set; }

        /// <summary>
        /// <p>JSON: Original _meta of a single resource</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Meta")]
        public string Meta{ get; set; }

        /// <summary>
        /// <p>MIME type. The HTML of the MCP App is text/html;profile=mcp-app</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MimeType")]
        public string MimeType{ get; set; }

        /// <summary>
        /// <p>Text content. Either this field or blob is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// <p>Resource URI</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uri")]
        public string Uri{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Blob", this.Blob);
            this.SetParamSimple(map, prefix + "Meta", this.Meta);
            this.SetParamSimple(map, prefix + "MimeType", this.MimeType);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "Uri", this.Uri);
        }
    }
}

