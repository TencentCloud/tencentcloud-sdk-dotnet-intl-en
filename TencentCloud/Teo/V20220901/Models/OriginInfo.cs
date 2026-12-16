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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class OriginInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Origin server type. Valid values:</p><li>IP_DOMAIN: IPV4, IPV6, or domain name origin server;</li><li>COS: Tencent Cloud COS object storage origin server;</li><li>AWS_S3: AWS S3 object storage origin server;</li><li>ORIGIN_GROUP: Origin server group type origin server;</li><li>VOD: Video on Demand;</li><li>SPACE: Origin server offload, currently available only to allowlisted users;</li><li>LB: Load balancer, currently available only to allowlisted users.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginType")]
        public string OriginType{ get; set; }

        /// <summary>
        /// <p>Origin server address. The value varies depending on the value of OriginType:</p><li>When OriginType = IP_DOMAIN, this parameter is an IPv4, IPv6 address, or domain name;</li><li>When OriginType = COS, this parameter is the access domain name of the COS bucket;</li><li>When OriginType = AWS_S3, this parameter is the access domain name of the S3 bucket;</li><li>When OriginType = ORIGIN_GROUP, this parameter is the origin server group ID; Cross-site referencing of origin server group IDs from other sites is supported;</li><li>When OriginType = VOD, this parameter is the Video on Demand application ID;</li><li>When OriginType = LB, this parameter is the load balancer instance ID, and this feature is currently available only to allowlisted users; Cross-site referencing of load balancer instance IDs from other sites is supported;</li><li>When OriginType = SPACE, this parameter is the origin server offload space ID, and this feature is currently available only to allowlisted users.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Origin")]
        public string Origin{ get; set; }

        /// <summary>
        /// <p>Backup origin server group ID. This parameter takes effect only when OriginType = ORIGIN_GROUP. This field is a legacy feature. After it is called, configuration cannot be modified in the console. To use this feature, submit a ticket for consultation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupOrigin")]
        public string BackupOrigin{ get; set; }

        /// <summary>
        /// <p>Specifies whether access to private object storage origin servers is allowed. This parameter takes effect only when OriginType = COS or AWS_S3. Valid values:</p><li>on: Use private authentication;</li><li>off: Do not use private authentication.</li>If this field is not specified, the default value 'off' will be used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateAccess")]
        public string PrivateAccess{ get; set; }

        /// <summary>
        /// <p>Private authentication parameter. This parameter takes effect only when PrivateAccess = on.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateParameters")]
        public PrivateParameter[] PrivateParameters{ get; set; }

        /// <summary>
        /// <p>Custom origin-pull HOST header. This parameter takes effect only when OriginType = IP_DOMAIN. When OriginType is another origin server type, this parameter is not required and will cause an error if passed.<br>When OriginType = COS or AWS_S3, the origin-pull HOST header will be the same as the origin server domain name.<br>When OriginType = ORIGIN_GROUP, the origin-pull HOST header follows the configuration within the origin server group. If not configured, it defaults to the acceleration domain name.<br>When OriginType = VOD or SPACE, this header does not need to be configured and takes effect based on the corresponding origin-pull domain name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostHeader")]
        public string HostHeader{ get; set; }

        /// <summary>
        /// <p>VODEO sub-application ID. This parameter is required when OriginType = VODEO.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodeoSubAppId")]
        [System.Obsolete]
        public long? VodeoSubAppId{ get; set; }

        /// <summary>
        /// <p>VODEO distribution scope. This parameter is required when OriginType = VODEO. Valid values:</p><li>All: All buckets under the current application;</li> <li>Bucket: A specified bucket.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodeoDistributionRange")]
        [System.Obsolete]
        public string VodeoDistributionRange{ get; set; }

        /// <summary>
        /// <p>VODEO bucket ID. This parameter is required when OriginType = VODEO and VodeoDistributionRange = Bucket.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodeoBucketId")]
        [System.Obsolete]
        public string VodeoBucketId{ get; set; }

        /// <summary>
        /// <p>Video on Demand origin-pull scope. This parameter takes effect when OriginType = VOD. Valid values:<li>all: All files within the Video on Demand application corresponding to the current origin server;</li><li>bucket: Files within a specified bucket under the Video on Demand application corresponding to the current origin server. The bucket is specified by the parameter VodBucketId.</li>If this field is not specified, the default value 'all' will be used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodOriginScope")]
        public string VodOriginScope{ get; set; }

        /// <summary>
        /// <p>VOD bucket ID. This parameter is required when OriginType = VOD and VodOriginScope = bucket. Data source: storage ID of the bucket under the Video on Demand professional edition application.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodBucketId")]
        public string VodBucketId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OriginType", this.OriginType);
            this.SetParamSimple(map, prefix + "Origin", this.Origin);
            this.SetParamSimple(map, prefix + "BackupOrigin", this.BackupOrigin);
            this.SetParamSimple(map, prefix + "PrivateAccess", this.PrivateAccess);
            this.SetParamArrayObj(map, prefix + "PrivateParameters.", this.PrivateParameters);
            this.SetParamSimple(map, prefix + "HostHeader", this.HostHeader);
            this.SetParamSimple(map, prefix + "VodeoSubAppId", this.VodeoSubAppId);
            this.SetParamSimple(map, prefix + "VodeoDistributionRange", this.VodeoDistributionRange);
            this.SetParamSimple(map, prefix + "VodeoBucketId", this.VodeoBucketId);
            this.SetParamSimple(map, prefix + "VodOriginScope", this.VodOriginScope);
            this.SetParamSimple(map, prefix + "VodBucketId", this.VodBucketId);
        }
    }
}

