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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class CreateCHDFSBindingProductRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Names of metadata acceleration buckets to be bound
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountPoint")]
        public string MountPoint{ get; set; }

        /// <summary>
        /// Types of buckets which are divided into cos and lakefs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketType")]
        public string BucketType{ get; set; }

        /// <summary>
        /// Product name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// Engine name. When ProductName selects DLC products, this parameter must be specified. When ProductName selects other products, it can be unspecified.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineName")]
        public string EngineName{ get; set; }

        /// <summary>
        /// VPC information. When the product name is other, this parameter must be specified.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcInfo")]
        public VpcInfo[] VpcInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MountPoint", this.MountPoint);
            this.SetParamSimple(map, prefix + "BucketType", this.BucketType);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "EngineName", this.EngineName);
            this.SetParamArrayObj(map, prefix + "VpcInfo.", this.VpcInfo);
        }
    }
}

