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

    public class Evaluation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Evaluated resource ID, which is 0 to 256 characters in length.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceResourceId")]
        public string ComplianceResourceId{ get; set; }

        /// <summary>
        /// Evaluated resource type.
        /// Support
        /// QCS::CVM::Instance, QCS::CBS::Disk,QCS::VPC::Vpc,QCS::VPC::Subnet,QCS::VPC::SecurityGroup, QCS::CAM::User,QCS::CAM::Group,QCS::CAM::Policy,QCS::CAM::Role,QCS::COS::Bucket
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceResourceType")]
        public string ComplianceResourceType{ get; set; }

        /// <summary>
        /// Evaluated resource region.
        /// 0 to 32 characters in length.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceRegion")]
        public string ComplianceRegion{ get; set; }

        /// <summary>
        /// Compliance type. Value:
        /// COMPLIANT: compliant
        /// NON_COMPLIANT: non-compliance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceType")]
        public string ComplianceType{ get; set; }

        /// <summary>
        /// Supplementary information of non-compliant resources.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Annotation")]
        public Annotation Annotation{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ComplianceResourceId", this.ComplianceResourceId);
            this.SetParamSimple(map, prefix + "ComplianceResourceType", this.ComplianceResourceType);
            this.SetParamSimple(map, prefix + "ComplianceRegion", this.ComplianceRegion);
            this.SetParamSimple(map, prefix + "ComplianceType", this.ComplianceType);
            this.SetParamObj(map, prefix + "Annotation.", this.Annotation);
        }
    }
}

