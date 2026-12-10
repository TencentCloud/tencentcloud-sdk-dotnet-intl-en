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

namespace TencentCloud.Antiddos.V20250903.Models
{
    using System.Collections.Generic;

    public class ResourceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Six-segment resource identifier of the protected resource.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resource")]
        public string Resource{ get; set; }

        /// <summary>
        /// <p>Protected resource type.</p><p>Valid values:</p><ul><li>cvm: Cloud Virtual Machine</li><li>lighthouse: Lighthouse</li><li>clb: Cloud Load Balancer</li><li>eip: Elastic IP</li><li>waf: Web Application Firewall</li><li>teo_l7_domain: EdgeOne domain</li><li>teo_l4_proxy: EdgeOne L4 proxy</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>Protection status of the protected resource.</p><p>Valid values:</p><ul><li>protecting: Protection in progress</li><li>processing: Protection change in progress</li><li>disabling: Protection being disabled</li><li>disabled: Protection disabled</li><li>process_failed: Protection change failed</li><li>disabled_failed: Protection disabling failed</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Region to which the protected resource belongs, for example, <code>ap-beijing</code>.</p><p>If the resource type is EdgeOne-related, valid values of Region are as follows:</p><ul><li>global: Global area.</li><li>mainland: Chinese mainland area.</li><li>overseas: Global area (excluding the Chinese mainland).</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>Public access address.</p><ul><li>If the resource type is a cloud asset that provides access through a public IP, the corresponding public IP is returned.</li><li>If the resource type is a cloud asset that provides access through a domain name, the corresponding domain name is returned, for example, <a href="https://www.tencentcloud.com/document/product/214/86948?from_cn_redirect=1">domain-based load balancer instances</a>.</li><li>If the resource type is an EdgeOne L4 proxy or L7 domain, this field is not returned.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicAddresses")]
        public string[] PublicAddresses{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Resource", this.Resource);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamArraySimple(map, prefix + "PublicAddresses.", this.PublicAddresses);
        }
    }
}

