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

namespace TencentCloud.Lighthouse.V20200324.Models
{
    using System.Collections.Generic;

    public class InquirePriceRenewInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// IDs of the instances to be renewed. Each request can contain up to 50 instances at a time. You can get an instance ID from the `InstanceId` returned by the [DescribeInstances](https://intl.cloud.tencent.com/document/api/1207/47573?from_cn_redirect=1) API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// Parameter setting for prepaid mode. This parameter can specify the renewal period, whether to enable auto-renewal, and other attributes of the yearly/monthly subscribed instances.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceChargePrepaid")]
        public InstanceChargePrepaid InstanceChargePrepaid{ get; set; }

        /// <summary>
        /// Whether to renew the data disk. Default: `false`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewDataDisk")]
        public bool? RenewDataDisk{ get; set; }

        /// <summary>
        /// Whether to align the data disk expiration with the instance expiration time. Default: `false`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlignInstanceExpiredTime")]
        public bool? AlignInstanceExpiredTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamObj(map, prefix + "InstanceChargePrepaid.", this.InstanceChargePrepaid);
            this.SetParamSimple(map, prefix + "RenewDataDisk", this.RenewDataDisk);
            this.SetParamSimple(map, prefix + "AlignInstanceExpiredTime", this.AlignInstanceExpiredTime);
        }
    }
}

