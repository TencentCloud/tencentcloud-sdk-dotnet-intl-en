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

namespace TencentCloud.Tem.V20210701.Models
{
    using System.Collections.Generic;

    public class CreateResourceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Environment ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentId")]
        public string EnvironmentId{ get; set; }

        /// <summary>
        /// Resource type. Valid values: `CFS` (file system), `CLS` (log service), `TSE_SRE` (registry)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// Resource ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// Source channel
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceChannel")]
        public long? SourceChannel{ get; set; }

        /// <summary>
        /// Source of the resource. Values: `existing` (choose an existing resource), `creating` (create a new resource)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceFrom")]
        public string ResourceFrom{ get; set; }

        /// <summary>
        /// Resource extra configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConfig")]
        public string ResourceConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvironmentId", this.EnvironmentId);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "SourceChannel", this.SourceChannel);
            this.SetParamSimple(map, prefix + "ResourceFrom", this.ResourceFrom);
            this.SetParamSimple(map, prefix + "ResourceConfig", this.ResourceConfig);
        }
    }
}

