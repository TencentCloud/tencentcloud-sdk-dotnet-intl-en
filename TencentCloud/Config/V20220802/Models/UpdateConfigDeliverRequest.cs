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

namespace TencentCloud.Config.V20220802.Models
{
    using System.Collections.Generic;

    public class UpdateConfigDeliverRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Valid values: 0 (disabled) and 1 (enabled).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Delivery service name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliverName")]
        public string DeliverName{ get; set; }

        /// <summary>
        /// Six-segment resource format  
        /// COS:qcs::cos:$region:$account:prefix/$appid/$BucketName
        /// CLS:
        /// qcs::cls:$region:$account:cls/topicId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetArn")]
        public string TargetArn{ get; set; }

        /// <summary>
        /// clonfig_fix
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliverPrefix")]
        public string DeliverPrefix{ get; set; }

        /// <summary>
        /// Delivery Type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliverType")]
        public string DeliverType{ get; set; }

        /// <summary>
        /// Valid values: 1 (configuration changes), 2 (resource list), and 3 (all).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliverContentType")]
        public ulong? DeliverContentType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "DeliverName", this.DeliverName);
            this.SetParamSimple(map, prefix + "TargetArn", this.TargetArn);
            this.SetParamSimple(map, prefix + "DeliverPrefix", this.DeliverPrefix);
            this.SetParamSimple(map, prefix + "DeliverType", this.DeliverType);
            this.SetParamSimple(map, prefix + "DeliverContentType", this.DeliverContentType);
        }
    }
}

