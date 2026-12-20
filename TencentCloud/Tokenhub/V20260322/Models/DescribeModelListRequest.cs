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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class DescribeModelListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Model ID list. Supports up to 10, duplicates not supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIds")]
        public string[] ModelIds{ get; set; }

        /// <summary>
        /// <p>Model name list. A maximum of 10, duplicates not supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNames")]
        public string[] ModelNames{ get; set; }

        /// <summary>
        /// <p>Model type list, filter models of the specified type. A maximum of 10, no support for duplicates. Values: Text, Vision, Multimodal, Speech, Embedding.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelTypes")]
        public string[] ModelTypes{ get; set; }

        /// <summary>
        /// <p>Model tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string[] Tags{ get; set; }

        /// <summary>
        /// <p>Number of returned results. Default value: 20. Maximum value: 100.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>Offset. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ModelIds.", this.ModelIds);
            this.SetParamArraySimple(map, prefix + "ModelNames.", this.ModelNames);
            this.SetParamArraySimple(map, prefix + "ModelTypes.", this.ModelTypes);
            this.SetParamArraySimple(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
        }
    }
}

