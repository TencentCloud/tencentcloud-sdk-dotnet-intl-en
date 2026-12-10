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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class InquirePriceModifyWorkspacesChargeTypeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>List of workspace IDs. The billing mode of workspaces in each request must be the same.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceIds")]
        public string[] SpaceIds{ get; set; }

        /// <summary>
        /// <p>Target billing mode to convert to. Currently, only `PREPAID` (converting from pay-as-you-go to monthly subscription) is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceChargeType")]
        public string SpaceChargeType{ get; set; }

        /// <summary>
        /// <p>Whether to only perform parameter and resource precheck. `true`: Do not initiate price inquiry, order grouping, or formal order placement; `false`: Perform the corresponding operations. Default value: `false`.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DryRun")]
        public bool? DryRun{ get; set; }

        /// <summary>
        /// <p>Prepaid parameters. `Period` and `RenewFlag` are optional fields. If not specified, the backend uses the default values `Period=1` and `RenewFlag=NOTIFY_AND_MANUAL_RENEW`.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceChargePrepaid")]
        public SpaceChargePrepaid SpaceChargePrepaid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "SpaceIds.", this.SpaceIds);
            this.SetParamSimple(map, prefix + "SpaceChargeType", this.SpaceChargeType);
            this.SetParamSimple(map, prefix + "DryRun", this.DryRun);
            this.SetParamObj(map, prefix + "SpaceChargePrepaid.", this.SpaceChargePrepaid);
        }
    }
}

