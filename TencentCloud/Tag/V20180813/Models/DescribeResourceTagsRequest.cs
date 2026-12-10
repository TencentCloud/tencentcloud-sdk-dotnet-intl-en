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

namespace TencentCloud.Tag.V20180813.Models
{
    using System.Collections.Generic;

    public class DescribeResourceTagsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Creator `uin`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUin")]
        public ulong? CreateUin{ get; set; }

        /// <summary>
        /// Resource region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRegion")]
        public string ResourceRegion{ get; set; }

        /// <summary>
        /// Service type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// Resource prefix
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourcePrefix")]
        public string ResourcePrefix{ get; set; }

        /// <summary>
        /// Unique resource ID. Queries with `ResourceId` only may be slow or fail to return results. We recommend you also enter `ServiceType`, `ResourcePrefix`, and `ResourceRegion` (which can be ignored for resources that don't have the region attribute) when entering `ResourceId`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// Data offset. Default value: 0. It must be an integer multiple of the `Limit` parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Number of entries per page. Default value: 15
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Whether it is a COS resource (0 or 1). This parameter is required when the entered `ResourceId` is a COS resource.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosResourceId")]
        public ulong? CosResourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CreateUin", this.CreateUin);
            this.SetParamSimple(map, prefix + "ResourceRegion", this.ResourceRegion);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "ResourcePrefix", this.ResourcePrefix);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "CosResourceId", this.CosResourceId);
        }
    }
}

