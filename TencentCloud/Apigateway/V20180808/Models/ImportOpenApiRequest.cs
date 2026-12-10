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

namespace TencentCloud.Apigateway.V20180808.Models
{
    using System.Collections.Generic;

    public class ImportOpenApiRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The unique ID of the service associated with the API
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// Content of the openAPI
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// Format of the content. Values: `YAML` (default), `JSON`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncodeType")]
        public string EncodeType{ get; set; }

        /// <summary>
        /// Version of the content. It can only be `openAPI` for now.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentVersion")]
        public string ContentVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "EncodeType", this.EncodeType);
            this.SetParamSimple(map, prefix + "ContentVersion", this.ContentVersion);
        }
    }
}

