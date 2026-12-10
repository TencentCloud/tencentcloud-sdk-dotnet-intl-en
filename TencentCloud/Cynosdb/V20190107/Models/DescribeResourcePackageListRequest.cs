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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class DescribeResourcePackageListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Unique ID of the resource package
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageId")]
        public string[] PackageId{ get; set; }

        /// <summary>
        /// Resource package name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageName")]
        public string[] PackageName{ get; set; }

        /// <summary>
        /// Resource package type
        /// CCU: compute resource package. DISK: storage resource package.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageType")]
        public string[] PackageType{ get; set; }

        /// <summary>
        /// Region of use for the resource package
        /// china: common in the Chinese mainland; overseas: common in Hong Kong (China), Macao (China), Taiwan (China), and overseas regions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageRegion")]
        public string[] PackageRegion{ get; set; }

        /// <summary>
        /// Resource pack status
        /// creating
        /// using: in use;
        /// expired
        /// normal_finish: used up;
        /// apply_refund: refund requested.
        /// refund: refunded.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string[] Status{ get; set; }

        /// <summary>
        /// Sort condition. Supported sort condition: startTime - effective time.
        /// expireTime: expiration time, packageUsedSpec: used capacity, packageTotalSpec: total storage capacity.
        /// Sequential arrangement by array.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string[] OrderBy{ get; set; }

        /// <summary>
        /// Sorting method. `DESC`: descending order. `ASC`: ascending order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderDirection")]
        public string OrderDirection{ get; set; }

        /// <summary>
        /// Offset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Limit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "PackageId.", this.PackageId);
            this.SetParamArraySimple(map, prefix + "PackageName.", this.PackageName);
            this.SetParamArraySimple(map, prefix + "PackageType.", this.PackageType);
            this.SetParamArraySimple(map, prefix + "PackageRegion.", this.PackageRegion);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
            this.SetParamArraySimple(map, prefix + "OrderBy.", this.OrderBy);
            this.SetParamSimple(map, prefix + "OrderDirection", this.OrderDirection);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

